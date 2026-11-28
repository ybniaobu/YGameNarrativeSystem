# SQLite 产物

文件：`narrative.db`，**一个库装所有章**。章节内容通过 `chapter_uid` 过滤加载，不为每章建一套表。

## 命名

| 表 | 名字 |
| :--- | :--- |
| 全局表 | `project`、`locale`、`chapters`、`characters`、`variables`、`conditions`、`effects` |
| 章节内容表 | `scenes`、`lines`、`line_links`，全部共享，用 `chapter_uid` 分章 |

```sql
-- 建表和导入前都要开；详见「打开数据库」
PRAGMA foreign_keys = ON;

-- 项目与语言
CREATE TABLE locale (
    id            TEXT NOT NULL PRIMARY KEY,
    display_name  TEXT NOT NULL
);

CREATE TABLE project (
    id              INTEGER PRIMARY KEY CHECK (id = 1),
    name            TEXT NOT NULL,
    version         TEXT NOT NULL,
    default_locale  TEXT NOT NULL REFERENCES locale(id) ON DELETE RESTRICT,
    output_format   TEXT NOT NULL CHECK (output_format IN ('json', 'sqlite', 'binary')),
    runtime_layout  TEXT NOT NULL CHECK (runtime_layout IN ('adjacency', 'csr')),
    binary_layout   TEXT NOT NULL CHECK (binary_layout IN ('edge_set', 'csr'))
);

-- 全局资源
CREATE TABLE chapters (
    uid          INTEGER PRIMARY KEY CHECK (uid BETWEEN 1 AND 4294967295), -- 32 位
    id           TEXT NOT NULL UNIQUE,
    title        TEXT NOT NULL DEFAULT '{}' CHECK (json_valid(title))   -- {"zh_cn":"第一章 雨夜","en_us":"Chapter 1"}
);

CREATE TABLE characters (
    uid         INTEGER PRIMARY KEY CHECK (uid BETWEEN 1 AND 4294967295), -- 32 位
    id          TEXT NOT NULL UNIQUE,
    name        TEXT NOT NULL DEFAULT '{}' CHECK (json_valid(name)),   -- {"zh_cn":"琳","en_us":"Lin"}
    portrait    TEXT,
    color       TEXT
);

CREATE TABLE variables (
    var_name      TEXT NOT NULL PRIMARY KEY,
    type          TEXT NOT NULL CHECK (type IN ('int', 'bool', 'float')),
    default_value TEXT
);

CREATE TABLE conditions (
    condition_id TEXT NOT NULL PRIMARY KEY,
    expr         TEXT NOT NULL
);

CREATE TABLE effects (
    uid     INTEGER PRIMARY KEY CHECK (uid > 0), -- 64 位
    id      TEXT NOT NULL,                       -- 指令组 ID，同组多行
    seq     INTEGER NOT NULL CHECK (seq >= 1),
    op      TEXT NOT NULL
              CHECK (op IN ('var_add', 'var_set', 'flag_set', 'item_add',   'item_remove', 'unlock', 'audio', 'custom')),
    target  TEXT,
    value   TEXT,
    UNIQUE (id, seq)
);

-- 章节内容：line 先建，scene 的 entry_line 引用它
CREATE TABLE lines (
    uid           INTEGER PRIMARY KEY CHECK (uid > 0), -- 64 位
    id            TEXT NOT NULL UNIQUE,
    chapter_uid   INTEGER NOT NULL REFERENCES chapters(uid) ON DELETE CASCADE,
    display_type  TEXT NOT NULL
                    CHECK (display_type IN ('common', 'option', 'stage', 'event')),
    flow_type     TEXT NOT NULL
                    CHECK (flow_type IN ('next', 'choice', 'random', 'end')),
    character_uid INTEGER REFERENCES characters(uid) ON DELETE RESTRICT,
    texts         TEXT NOT NULL DEFAULT '{}' CHECK (json_valid(texts)),  -- {"zh_cn":"你来了。","en_us":"You're here."}
    once          INTEGER NOT NULL DEFAULT 0 CHECK (once IN (0, 1)),
    visible_if    TEXT REFERENCES conditions(condition_id) ON DELETE RESTRICT,
    enabled_if    TEXT REFERENCES conditions(condition_id) ON DELETE RESTRICT
);

CREATE TABLE scenes (
    uid          INTEGER PRIMARY KEY CHECK (uid > 0), -- 64 位
    id           TEXT NOT NULL UNIQUE,
    chapter_uid  INTEGER NOT NULL REFERENCES chapters(uid) ON DELETE CASCADE,
    entry_line   INTEGER NOT NULL REFERENCES lines(uid) ON DELETE RESTRICT
);

CREATE TABLE line_links (
    uid          INTEGER PRIMARY KEY CHECK (uid > 0), -- 64 位
    chapter_uid  INTEGER NOT NULL REFERENCES chapters(uid) ON DELETE CASCADE,
    from_line    INTEGER NOT NULL REFERENCES lines(uid) ON DELETE CASCADE,
    to_line      INTEGER NOT NULL REFERENCES lines(uid) ON DELETE CASCADE,
    seq          INTEGER NOT NULL CHECK (seq >= 1),
    UNIQUE (from_line, seq)
);

-- 外键子表的列必须建索引
CREATE INDEX ix_lines_chapter     ON lines(chapter_uid);
CREATE INDEX ix_lines_character   ON lines(character_uid);
CREATE INDEX ix_lines_visible     ON lines(visible_if);
CREATE INDEX ix_lines_enabled     ON lines(enabled_if);
CREATE INDEX ix_scenes_chapter    ON scenes(chapter_uid);
CREATE INDEX ix_scenes_entry      ON scenes(entry_line);
CREATE INDEX ix_line_links_chapter ON line_links(chapter_uid);
CREATE INDEX ix_line_links_to     ON line_links(to_line);
```

`line_links` 的 `UNIQUE(from_line, seq)` 已自动生成 `from_line` 的索引，不需要再建。  
`lines.texts` 是本地化 JSON；需要按语言统计时，可以用 `json_extract`，或由应用层解析。SQLite 需启用 JSON1 扩展（现代 SQLite 默认自带）。

外键只保证 UID 存在，不保证 `scenes.entry_line` 和 `scene` 属于同一章，也不保证 `line_links` 两端属于同一章，bake 需要额外校验这些章节一致性。

## 打开数据库

外键默认是**关**的，而且这类设置是**连接级**的，每个新连接都要执行。一套常用配置：

```csharp
var conn = new SqliteConnection("narrative.db");
conn.ExecuteNonQuery("""
PRAGMA journal_mode = WAL;        -- 建库时设一次，写进库文件后永久有效
PRAGMA synchronous  = NORMAL;     -- WAL 下足够安全，比默认 FULL 快一个量级
PRAGMA busy_timeout = 5000;       -- 锁冲突等 5 秒再报错；默认 0 是立刻失败
PRAGMA foreign_keys = ON;         -- 外键，默认关
PRAGMA cache_size   = -32000;     -- 约 32MB 页缓存，负数是 KiB
PRAGMA mmap_size    = 268435456;  -- 256MB 内存映射，读多时更快
"""u8);
```

收口成一个入口，避免某处漏掉：

```csharp
public static class Db
{
    public static SqliteConnection Open(string path, bool readOnly = false)
    {
        var conn = new SqliteConnection(path);
        conn.ExecuteNonQuery("""
        PRAGMA journal_mode = WAL;
        PRAGMA synchronous  = NORMAL;
        PRAGMA busy_timeout = 5000;
        PRAGMA foreign_keys = ON;
        PRAGMA cache_size   = -32000;
        PRAGMA mmap_size    = 268435456;
        """u8);
        if (readOnly)
            conn.ExecuteNonQuery("PRAGMA query_only = ON;"u8);
        return conn;
    }
}
```

| PRAGMA | 生效范围 | 说明 |
|---|---|---|
| `journal_mode = WAL` | **写进库文件，设一次永久有效** | 读写互不阻塞。副作用是目录多出 `-wal` / `-shm`，备份打包要一起带走；不能放网络盘；只读打开时改不了 |
| `synchronous` | 连接级 | `NORMAL` 在 WAL 下足以防崩溃损坏，只是断电可能丢最后一个事务 |
| `busy_timeout` | 连接级 | 拿不到锁时等待的毫秒数，纯只读不需要 |
| `foreign_keys` | 连接级 | 外键开关 |
| `query_only` | 连接级 | 让连接变成只读，误写直接报错 |
| `cache_size` | 连接级 | 负值表示 KiB |
| `mmap_size` | 连接级 | 内存映射大小，小库可以不设 |

### 元数据

| PRAGMA | 用途 |
|---|---|
| `application_id` | 4 字节标记"这是对话系统的库"，打开陌生 db 时能识别 |
| `user_version` | 4 字节整数，存 schema 版本；bake 写入，运行时校验 |

`user_version` 相当于把版本号写进库文件本身，不需要额外的 sidecar 文件。

### 发版前

```sql
PRAGMA wal_checkpoint(TRUNCATE);   -- 把 -wal 里的数据合并回主文件
PRAGMA integrity_check;            -- 页面级自检
PRAGMA foreign_key_check;          -- 外键自检，返回空表示没有悬空引用
ANALYZE;                           -- 导入大量数据后更新统计信息
```

第一条最关键：WAL 模式下最近的写入可能还在 `-wal` 里，只拷 `narrative.db` 会静默丢失数据。

长期运行的库可以用 `PRAGMA optimize;` 替代 `ANALYZE`——它只在统计信息过期时才真正干活。

### 不建议碰

| PRAGMA | 原因 |
|---|---|
| `locking_mode = EXCLUSIVE` | 省一点锁开销，但多进程访问会卡死 |
| `temp_store = MEMORY` | 查询不建临时表，无收益 |
| `secure_delete` | 给敏感数据用的，拖慢写入 |
| `journal_mode = MEMORY` / `OFF` | 崩溃会损坏库 |

## 外键约束

| 约束 | 能不能建成外键 |
|---|---|
| `lines.character_uid` → `characters.uid` | ✅ 目标表固定 |
| `scenes.chapter_uid` → `chapters.uid` | ✅ |
| `scenes.entry_line` → `lines.uid` | ✅ |
| `lines.chapter_uid` → `chapters.uid` | ✅ |
| `line_links.chapter_uid` → `chapters.uid` | ✅ |
| `line_links.from_line` / `to_line` → `lines.uid` | ✅ 同章内容表 |
| `project.default_locale` → `locale.id` | ✅ 单例 |

`scene_links` 不进入烘焙产物，因此没有 `scene_links` 外键。

还有一个 SQLite 的坑：**文本主键不隐含 `NOT NULL`**。`locale.id TEXT PRIMARY KEY`、`chapters.id TEXT UNIQUE` 这类文本键仍要显式写 `NOT NULL`；本文件的 `TEXT` 主键都已经写了。`INTEGER PRIMARY KEY` 是 rowid 别名，不需要额外写 `NOT NULL`。

`lines.visible_if` / `enabled_if` 引用 `conditions.condition_id`；`conditions` 表当前已经建好，所以这两列有外键保护。

## 查询

**按章节加载内容：**

```sql
SELECT * FROM scenes     WHERE chapter_uid = ?;
SELECT * FROM lines      WHERE chapter_uid = ?;
SELECT * FROM line_links WHERE chapter_uid = ?;
```

**某个 choice 节点的选项，按显示顺序：**

```sql
SELECT e.seq, e.to_line,
       json_extract(n.texts, '$.' || (SELECT default_locale FROM project WHERE id = 1)) AS label,
       n.once
FROM line_links e
JOIN lines n ON n.uid = e.to_line
WHERE e.from_line = (SELECT uid FROM lines WHERE id = 'ch01_l000005')
ORDER BY e.seq;
```

**没写默认文案的节点：**

```sql
SELECT id FROM lines
WHERE display_type IN ('common', 'option')
  AND (
    json_extract(texts, '$.' || (SELECT default_locale FROM project WHERE id = 1)) IS NULL
    OR json_extract(texts, '$.' || (SELECT default_locale FROM project WHERE id = 1)) = ''
  );
```

**分支最密的节点：**

```sql
SELECT from_line, COUNT(*) AS n
FROM line_links
GROUP BY from_line
ORDER BY n DESC
LIMIT 5;
```

**某一章的不可达节点：**

```sql
WITH RECURSIVE reach(uid) AS (
  SELECT entry_line FROM scenes
  WHERE chapter_uid = (SELECT uid FROM chapters WHERE id = 'ch01')
  UNION
  SELECT e.to_line FROM line_links e
  JOIN reach r ON e.from_line = r.uid
)
SELECT id FROM lines
WHERE chapter_uid = (SELECT uid FROM chapters WHERE id = 'ch01')
  AND uid NOT IN (SELECT uid FROM reach);
```

**某个语言还缺翻译的台词：**

```sql
SELECT l.id
FROM lines l
WHERE l.chapter_uid = (SELECT uid FROM chapters WHERE id = 'ch01')
  AND l.display_type IN ('common', 'option')
  AND (
    json_extract(l.texts, '$.en_us') IS NULL
    OR json_extract(l.texts, '$.en_us') = ''
  );
```

**列出所有表：**

```sql
SELECT name FROM sqlite_master
WHERE type = 'table' AND name NOT LIKE 'sqlite_%'
ORDER BY name;
```
