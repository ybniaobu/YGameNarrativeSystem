# Binary 产物格式

> 状态：设计草案 v0.2（2026-11-28）
> 所属：[对话系统总体设计.md](../对话系统总体设计.md) 第 11 节
> 目标：运行时直接加载的二进制格式，章节使用 CSR；不替代 JSON/SQLite 的工具用途。

## 1. 文件

一个 `story.bin` 装所有章：

```text
story.bin
├── Header
├── String Table
├── Global Section
├── Chapter Directory
└── Chapter Blobs（按章连续存放）
```

- 固定小端序（little-endian）。
- 所有段 4 字节对齐；含 `u64` 的 entry 按 8 字节对齐。
- 所有字符串进入统一字符串表，段内只存 `string_ref`（u32，字符串表内偏移）。
- 所有索引都是 0 基数组下标。
- `0xFFFFFFFF` 表示空字符串引用 / 空索引；`null` 在读取时映射。

## 2. Header

| 偏移 | 类型 | 字段 | 说明 |
|---:|---|---|---|
| 0 | `u8[4]` | `magic` | `YNRB` |
| 4 | `u16` | `format_version` | 当前 2 |
| 6 | `u16` | `schema_version` | 数据 schema 版本，当前 2 |
| 8 | `u32` | `flags` | bit0：压缩；其余保留 |
| 12 | `u32` | `crc32` | 从 Header 之后到文件末尾的 CRC32 |
| 16 | `u32` | `string_table_offset` | 字符串表起始 |
| 20 | `u32` | `string_table_size` | 字符串表字节数 |
| 24 | `u32` | `global_offset` | 全局段起始 |
| 28 | `u32` | `global_size` | 全局段字节数 |
| 32 | `u32` | `chapter_directory_offset` | 章节目录起始 |
| 36 | `u32` | `chapter_count` | 章节数 |
| 40 | `u32` | `uncompressed_size` | 压缩时解压后大小；未压缩为 0 |

Header 固定 44 字节。

## 3. String Table

```text
u32 string_count
entry[string_count]:
    u32 byte_length
    u8[byte_length] utf8
```

- 字符串不要求 NUL 结尾。
- 允许重复；烘焙时可选去重，去重顺序必须稳定（按首次使用顺序）。
- `string_ref` 指向 entry 的起始偏移（即 `byte_length` 字段的偏移）。
- `string_ref` 是相对字符串表起始的偏移；先将 `0xFFFFFFFF` 作为 `null` 处理。对非空引用，先校验 `4 <= string_ref` 且 `(u64)string_ref + 4 <= string_table_size`，再读取长度并校验 `(u64)string_ref + 4 + byte_length <= string_table_size`。
- 字符串表只存文本和业务 ID；UID 不进字符串表。

## 4. Global Section

```text
u32 project_field_count
entry[project_field_count]:
    string_ref key
    string_ref value

u32 locale_count
entry[locale_count]:
    string_ref locale_id
    string_ref display_name
    u16 sort_order
    u16 reserved

u32 global_text_count
entry[global_text_count]:
    u8 owner_kind          // 0 chapter title, 1 character name
    u8[3] padding
    u32 owner_index
    u16 locale_index
    u16 reserved
    string_ref text

u32 chapter_count
entry[chapter_count]:
    u32 uid                // 32 位
    string_ref id
    u32 title_text_start
    u32 title_text_count

u32 character_count
entry[character_count]:
    u32 uid                // 32 位
    string_ref id
    u32 name_text_start
    u32 name_text_count
    string_ref portrait
    string_ref color

u32 variable_count
entry[variable_count]:
    string_ref var_name
    u8 type                // 0 int, 1 bool, 2 float
    u8[3] padding
    string_ref default_value

u32 condition_count
entry[condition_count]:
    string_ref condition_id
    string_ref expr

u32 effect_count
entry[effect_count]:
    u64 uid                // 64 位
    string_ref id          // 指令组 ID
    u32 seq
    u8 op                  // 0 var_add, 1 var_set, 2 flag_set, 3 item_add,
                           // 4 item_remove, 5 unlock, 6 audio, 7 custom
    u8[3] padding
    string_ref target
    string_ref value
```

- `chapter_count` 在 Header 和 Global 段各出现一次，必须一致。
- `global_texts` 存章节标题和角色名的所有语言，`owner_index` 分别指向 `chapters` / `characters` 数组。
- `locale_index` 指向 `locale` 数组；默认语言由 `project.default_locale` 决定。
- `title_text_count` / `name_text_count` 为 0 表示没有文本。
- `chapter` 不存入口台词；入口在 `scenes.entry_line`。
- `project` 继续用 key/value 保存 `name`、`version`、`default_locale`、`output_format`、`runtime_layout`、`binary_layout`。
- `variables`、`conditions`、`effects` 只保留运行时字段；`note`、`desc` 等编辑器字段不写入。

## 5. Chapter Directory

```text
u32 count
entry[count]:
    u32 chapter_uid
    string_ref chapter_id
    u32 blob_offset
    u32 blob_size
```

- 按 `chapters.id` 排序。
- 运行时可以按 `chapter_id` 或 `chapter_uid` 查目录，只加载需要的章。

## 6. Chapter Blob

```text
u32 chapter_uid
string_ref chapter_id
u32 scene_count
u32 line_count
u32 link_count
u32 text_count
```

### 6.1 Scenes

```text
entry[scene_count]:
    u64 uid
    string_ref id
    u32 entry_line_index      // lines 数组下标
```

- `entry_line_index` 必须指向本章 `lines` 数组。
- `scene_links` 是编辑器草图，不进入 Binary。

### 6.2 Lines

```text
entry[line_count]:
    u64 uid
    string_ref id
    u8 display_type           // 0 common, 1 option, 2 stage, 3 event
    u8 flow_type              // 0 next, 1 choice, 2 random, 3 end
    u16 flags                 // bit0 once
    u32 character_index       // 0xFFFFFFFF 表示旁白/空
    u32 text_start            // line_texts 起始下标
    u32 text_count
    string_ref visible_if
    string_ref enabled_if
```

- `comment` 节点不烘焙。
- `character_index` 指向 Global 段的 `characters` 数组。
- `visible_if` / `enabled_if` 是 `conditions.condition_id`；没有条件时为 `0xFFFFFFFF`。
- `text_start/text_count` 指向 6.4 的 `line_texts`；默认语言也放在里面。

### 6.3 Line Links（CSR）

```text
u32 row_ptr[line_count + 1]
u32 col_idx[link_count]
LinkMeta link_meta[link_count]:
    u64 uid
    u32 seq
    u32 reserved
```

- `row_ptr[i] .. row_ptr[i+1]` 是第 `i` 条台词的后继在 `col_idx` / `link_meta` 中的范围。
- `col_idx` 存目标台词的下标。
- 边按 `from_line_index` 升序、再按 `seq` 升序排列。
- `once`、`visible_if`、`enabled_if` 已移到 `lines` 上，不再存在边里。
- `line_links` 的 `label`、`note` 是编辑器字段，不进入 Binary。

### 6.4 Line Texts

```text
entry[text_count]:
    u32 line_index
    u16 locale_index
    u16 reserved
    string_ref text
```

- 按 `line_index` 升序；同一条台词内按 `locale_index` 升序。
- `locale_index` 指向 Global 段的 `locales` 数组。
- 默认语言文本也在里面，不再单独存 `default_text`。
- 缺失翻译不写 entry；运行时按默认语言回退。

## 7. 对齐与填充

- 每个段起始 4 字节对齐；含 `u64` 的 entry 起始按 8 字节对齐。
- 每个 entry 按字段自然对齐；`u8` 后补 3 字节，保证 `u32/string_ref` 对齐。
- 数组之间补 0 到 4 字节边界；含 `u64` 的数组补到 8 字节。
- 读取端不要依赖 C# 的 `StructLayout` 默认值；用显式偏移读取。

## 8. CRC 与校验

- `crc32` 覆盖 Header 之后到文件末尾的全部字节；Header 本身不参与。
- 加载时依次校验：
  1. `magic == "YNRB"`
  2. `format_version == 2`
  3. `schema_version` 与运行时期望一致
  4. 所有 offset/size 在文件范围内
  5. `string_ref` 在字符串表范围内
  6. `row_ptr[0] == 0`，`row_ptr` 单调不减，末项等于 `link_count`
  7. 每个 `col_idx` 值小于 `line_count`；`line_index`、`locale_index`、非空 `character_index`、`entry_line_index` 在范围内
  8. 同一 `line_texts` 的 `(line_index, locale_index)` 不重复
- 任一失败直接抛错，不尝试修复。

## 9. 压缩

`flags` bit0：

- 0：不压缩。
- 1：除 Header 外的内容用 LZ4 block 压缩；Header 的 `uncompressed_size` 存解压后大小。
- 第一版可以不实现压缩，只保留 flag。

## 10. 确定性

同一份构建结果重复烘焙，`story.bin` 必须字节一致：

- 字符串去重按首次使用顺序。
- `chapters` 按 `id`，再按 `uid`。
- `characters` 按 `id`，再按 `uid`。
- `scenes` 按 `id`，再按 `uid`。
- `lines` 按 `uid`，再按 `id`。
- `line_links` 按 `from_line_index`、`seq`、`uid`。
- `line_texts` 按 `line_index`、`locale_index`。
- `global_texts` 按 `owner_kind`、`owner_index`、`locale_index`。
- `effects` 按 `id`、`seq`、`uid`。
- 所有 padding 写 0。

## 11. 运行时加载

```csharp
public sealed class DialogueBinary
{
    public DialogueDatabase Database { get; }
    public DialogueGraph LoadChapter(string chapterId);
}
```

- 启动时 mmap/读入整个 `story.bin`，做一次校验。
- `DialogueGraph` 直接引用 `ReadOnlySpan<byte>` 上的数组视图，或拷成 `int[]`/`uint[]`。
- 章节按需加载：用目录 offset/size 定位 blob，不解析其他章。
- JSON/SQLite loader 也返回同一个 `DialogueGraph`，Runner 不感知格式。

## 12. 与 JSON/SQLite 的对应

| Binary | JSON | SQLite |
|---|---|---|
| Global 段 | `dialogue_global.json` | 全局表 |
| Chapter blob | `{chapter_id}.json` | 共享内容表按 `chapter_uid` 过滤 |
| `row_ptr` / `col_idx` | `line_links` 分组 | `line_links` |
| `line_texts` | `lines.texts` | `lines.texts` |
| `global_texts` | `chapters.title` / `characters.name` | `chapters.title` / `characters.name` |
| `effects` | `effects` | `effects` |

字段语义以 [叙事数据结构.md](../叙事数据结构.md) 为准；Binary 只是布局不同。
