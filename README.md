# LiveSplit用コンポーネント

`EnemyStatus ver1.0`

---

## 概要

LiveSplit上に敵のステータスを追加します。  
また、ダメージ量を入れてEnterを押下することで残りHPの計算が出来ます。  
LvやHPは特定区間だけ非表示にすることが可能で、Enemy2 nameに一言コメントとして使えます。

---

## コンポーネント追加方法

`LiveSplit.EnemyStatus.dll`をLivesplitの`Component`フォルダ内に入れてからLiveSplitを起動してください。  
`LayoutEditor` > `"+"` > `"Information"` > `"EnemyStatus"`を選択するとコンポーネントが追加されます。

---

## 敵データの設定方法

`LayoutEditor` > `"Layout"`に`"EnemyStatus"`のタブが追加されます。  
ここでステータスやフォント、位置の設定を行います。

### Display

- `Display Mode`：表示する区間数を指定します。
  - `Current Only`だと現在の区間のみ表示
  - `Multiple Splits`だと複数区間の表示
- `Visible Splits`：Display ModeでMultiple Splitにした際に表示する区間数を設定します。
- `Segment`：どの区間かを指定します。
- `Enemy 1 Name`：敵の名前を入力します。
- `Enemy 1 Lv.`：敵のLv.を入力します。
- `HP`：敵のHPを入力します。
- `Enemy 2 Name`：敵2の名前を入力します。
  - 敵が2体の時、部位がある時に使います。
- `Enemy 2 Lv.`：敵2のLv.を入力します。
- `HP`：敵2のHPを入力します。
- `icon`：アイコンを横の`Browse`で選択します。
  - 表示されるファイル名は`親フォルダ\ファイル名`ですが、内部ではフルパスで取得されています。

### Appearance

- Enemy 1 とEnemy 2 のLv.とHPの表示or非表示を設定します。
  - ※Enemy 2を両方非表示にすると、Enemy 2 Nameに何か文字があってもLvやHPが表示されません。
- `Font`や`Name Font Size`で敵名のフォントとフォントサイズを変更します。
- `Name X`などのXがある物は、敵名やLvなどの文字のX座標指定に使います。
  - 作成者としては、`Name X=229`、`Lv Column X=245`、`HP Column X=515`が使いやすいと思っています。
- `Icon Size`はアイコンのサイズです。下の`Row Gap`(行の高さ)と組み合わせて調整します。
- Color系は敵名やLv.やHPなどの文字色の設定です。
- `Text Outline`は文字の縁取りです。

### 操作方法

- `Control`内にある`HP Control`を起動
  - デフォルト設定では画面中央に出てきます。
  - ウィンドウの位置を変えて閉じた場合、LiveSplitを再起動するまでは前回位置で開きます。
- 「－」を押せば現在HPを減らす(ダメージ反映)
- 「＋」を押せば現在HPを増やす(回復された時など)
- 「全回復」は、敵がHP全回復行動を使った場合、部位復活に使います。
  - 全体のn%回復はVer1.1で実装予定です。
- ボタンで攻撃か回復のどちらかを選択した状態で、テキストボックスに値を入力⇒Enterで反映されます。

---

## 連絡先

伯爵  
X：[伯爵(@fire100_pad)さん/X](https://x.com/fire100_pad)

不具合報告・要望等はこちらまでお願いします。  
ただし必ずしも対応するとは限りません。

---

## 著作権と利用について

本コンポーネントの製作者は伯爵であり、著作権は製作者にあります。  
本コンポーネントはフリーソフトです。  
本コンポーネントの利用により何らかの損害等が発生しても製作者は責任を負いません。  
本コンポーネントの無断での再配布、転載は禁止します。

### ハートアイコンについて

HP表示のハートアイコンには Bootstrap Icons の `suit-heart-fill` を使用しています。

- アイコン: `suit-heart-fill`
- 配布元: [Bootstrap Icons - suit-heart-fill](https://icons.getbootstrap.com/icons/suit-heart-fill/)
- ライセンス: MIT License
- Copyright: The Bootstrap Authors

## 更新履歴

### 2026/08/13 ver1.0

試作版公開

### 2026/08/10

製作開始

## ビルドについて

本コンポーネントをソースコードからビルドする場合は、
以下の環境が必要です。

- .NET Framework 4.8.1
- LiveSplit

リポジトリとLiveSplitを以下のように配置してください。

```text
作業フォルダ/
├─ LiveSplit.EnemyStatus/
└─ LiveSplit/
```

`LiveSplit` フォルダには、LiveSplit本体のファイルを配置してください。

本プロジェクトでは以下のDLLを参照します。

- `LiveSplit.Core.dll`
- `UpdateManager.dll`

