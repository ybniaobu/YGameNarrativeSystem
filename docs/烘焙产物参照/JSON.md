# JSON 产物

| 文件 | 内容表 |
| :--- | :--- |
| `narrative.json` | `project` `chapters` `characters` `variables` `conditions` `effects` |
| `{chapter_id}.json` | `lines` `line_links` `scenes` |

JSON 是烘焙产物，不是编辑器工作库。字段以 [叙事数据结构.md](../叙事数据结构.md) 为准，编辑器内部字段默认不进入运行时，但有些字段会存在，方便运行时调试。

## 结构

- 顶层是一个对象。
- 每张表都是一个对象，**默认以 UID 的十进制字符串为键**。
- 值中不再重复 UID 键，但保留业务 `id`，方便调试和日志。

| 表 | 键 | 说明 |
| :--- | :--- | :--- |
| `chapters` | `uid` | 32 位 UID |
| `characters` | `uid` | 32 位 UID |
| `variables` | `var_name` | 文本主键 |
| `conditions` | `condition_id` | 文本主键 |
| `effects` | `id` | 指令组 ID；值是该组的指令数组 |
| `lines` | `uid` | 64 位 UID |
| `line_links` | `from_line` | 起始台词的 UID，值是出边数组 |
| `scenes` | `uid` | 64 位 UID |

> UID 在 JSON 中一律使用字符串，不要用 number，否则解析有风险，可能会丢失精度。

所有本地化字段统一为 `{locale_id: text}` 对象，默认语言也放在里面；默认语言由 `project.default_locale` 决定。

## 值（除键外的字段）

### project

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `name` | string | 项目名称 |
| `version` | string | 项目版本 |
| `default_locale` | string | 默认语言，如 `zh_cn` |
| `locale` | array | `{ "id": "zh_cn", "display_name": "简体中文" }` |
| `output_format` | string | `json` / `sqlite` / `binary` |
| `runtime_layout` | string | `adjacency` / `csr` |
| `binary_layout` | string/null | `edge_set` / `csr`，仅 `binary` 有效 |

### chapters

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `id` | string | 业务 ID，如 `ch01` |
| `title` | object | 所有语言标题，含默认语言，如 `{"zh_cn":"第一章 雨夜","en_us":"Chapter 1"}` |

### characters

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `id` | string | 业务 ID，如 `char_0001_lin` |
| `name` | object | 所有语言显示名，含默认语言，如 `{"zh_cn":"琳","en_us":"Lin"}` |
| `portrait` | string/null | 立绘资源地址 |
| `color` | string/null | 名字颜色，如 `#E8A0A0` |

### variables

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `type` | string | `int` / `bool` / `float` |
| `default` | number/boolean/null | 与 `type` 对应的默认值 |

### conditions

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `expr` | string | 受限 DSL 表达式 |

### effects

键是组 `id`，值是数组。每个元素：

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `uid` | string | 指令行 UID |
| `seq` | number | 组内执行顺序，从 1 开始 |
| `op` | string | `var_add` / `var_set` / `flag_set` / `item_add` / `item_remove` / `unlock` / `audio` / `custom` |
| `target` | string/null | 变量名、道具 ID、音效名等 |
| `value` | string/null | 操作值 |

### scenes

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `id` | string | 场景业务 ID，如 `ch01_s0001` |
| `entry_line` | string | 入口台词 UID |

`scene_links` 是编辑器草图，不烘焙。

### lines

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `id` | string | 业务 ID，如 `ch01_l000001` |
| `display_type` | string | `common` / `option` / `stage` / `event`；`comment` 不烘焙 |
| `flow_type` | string | `next` / `choice` / `random` / `end` |
| `character_uid` | string/null | 引用 `characters` 的 UID；旁白为 `null` |
| `once` | boolean | 是否只触发一次 |
| `visible_if` | string/null | 条件 ID；只适用于 option |
| `enabled_if` | string/null | 条件 ID；只适用于 option |
| `texts` | object | 所有语言文本，含默认语言，如 `{"zh_cn":"你来了。","en_us":"You're here."}` |

### line_links

键是 `from_line` 的 UID，值是出边数组。每个元素：

| 字段 | 类型 | 说明 |
| :--- | :--- | :--- |
| `uid` | string | 边 UID |
| `to_line` | string | 目标台词 UID |
| `seq` | number | 同一起点的显示顺序，从 1 开始 |
  
没有出边的节点不写键，运行时视为空数组。


## 示例
### narrative.json

```json
{
  "project": {
    "name": "雨夜",
    "version": "0.4.0",
    "default_locale": "zh_cn",
    "output_format": "json",
    "runtime_layout": "adjacency",
    "binary_layout": "edge_set",
    "locale": [
      { "id": "zh_cn", "display_name": "简体中文" },
      { "id": "en_us", "display_name": "English" },
      { "id": "ja_jp", "display_name": "日本語" }
    ]
  },
  "chapters": {
    "1001": {
      "id": "ch01",
      "title": {
        "zh_cn": "第一章 雨夜",
        "en_us": "Chapter 1: Rainy Night"
      }
    }
  },
  "characters": {
    "2001": {
      "id": "char_0001_lin",
      "name": {
        "zh_cn": "琳",
        "en_us": "Lin",
        "ja_jp": "リン"
      },
      "portrait": "portrait_lin",
      "color": "#E8A0A0"
    }
  },
  "variables": {},
  "conditions": {
    "c_aff_lin_ge30": { "expr": "affection_lin >= 30" }
  },
  "effects": {
    "fx_open_door": [
      { "uid": "3001", "seq": 1, "op": "audio", "target": "sfx_door", "value": "1" }
    ]
  }
}
```

## {chapter_id}.json

```json
{
  "chapter_uid": "1001",
  "chapter_id": "ch01",
  "scenes": {
    "7001": {
      "id": "ch01_s0001",
      "entry_line": "5001"
    }
  },
  "lines": {
    "5001": {
      "id": "ch01_l000001",
      "display_type": "common",
      "flow_type": "next",
      "character_uid": null,
      "once": false,
      "visible_if": null,
      "enabled_if": null,
      "texts": {
        "zh_cn": "雨下了一整夜。",
        "en_us": "It rained all night."
      }
    },
    "5002": {
      "id": "ch01_l000002",
      "display_type": "common",
      "flow_type": "choice",
      "character_uid": "2001",
      "once": false,
      "visible_if": null,
      "enabled_if": null,
      "texts": {
        "zh_cn": "你来了。",
        "en_us": "You're here.",
        "ja_jp": "来たね。"
      }
    },
    "5003": {
      "id": "ch01_l000003",
      "display_type": "option",
      "flow_type": "next",
      "character_uid": null,
      "once": false,
      "visible_if": "c_aff_lin_ge30",
      "enabled_if": null,
      "texts": {
        "zh_cn": "我一直在等你。",
        "en_us": "I've been waiting."
      }
    },
    "5004": {
      "id": "ch01_l000004",
      "display_type": "common",
      "flow_type": "end",
      "character_uid": null,
      "once": false,
      "visible_if": null,
      "enabled_if": null,
      "texts": {
        "zh_cn": "结束。",
        "en_us": "The end."
      }
    }
  },
  "line_links": {
    "5001": [
      { "uid": "6001", "to_line": "5002", "seq": 1 }
    ],
    "5002": [
      { "uid": "6002", "to_line": "5003", "seq": 1 },
      { "uid": "6003", "to_line": "5004", "seq": 2 }
    ],
    "5003": [
      { "uid": "6004", "to_line": "5004", "seq": 1 }
    ]
  }
}
```