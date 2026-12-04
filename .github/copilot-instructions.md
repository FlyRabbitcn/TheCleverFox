# Copilot Instructions

## User Preferences

- 将来在生成或修改代码时，所有代码注释应使用中文。
- 当实现一个方法时，需要为该方法在方法体内分步骤进行注释，但不需要标明是第几步。
- 当用户要求创建“xx按钮”时，表示创建一个 `public`、可在编辑器拖拽赋值的 `Button` 组件；同时提供一个空的按钮监听方法，并在 `Awake` 中添加监听，无需取消监听。
- 所有 private 和 protected 字段以“m_”开头，且每个单词首字母大写命名，缩写命名需全部大写，所有缩写应改为全称。
- 所有 public 字段和方法无前缀，首字母大写命名。
- 所有的Button都要以Button结尾。
- 当监听全局事件时，在OnEnable中添加监听，在OnDisable中取消监听。
- 任何时候不允许省略 if 语句和lambda表达式的花括号“{}”。
- 在比较日期时，使用 DateTime 而不是字符串。

## Code Documentation

- 字段、属性和方法的注释统一使用单行<summary>注释（如 /// <summary>注释内容</summary>），方便鼠标悬停查看。
- 对编辑器拖拽赋值的字段不进行空判断（注册/注销监听时不做 null 检查）。
- unity 消息方法（Awake/Start/Update/OnEnable/OnTriggerXX2D 等）本身不写 summary 注释，但方法体内可以写 // 逻辑注释。
- override 方法不写注释（方法体 // 注释和 /// <summary> 都不写），基类 virtual 已说明。
- 方法体内的分步骤注释使用 // 注释（不标明第几步）。