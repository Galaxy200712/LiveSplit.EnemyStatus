# LiveSplit用コンポーネント

`EnemyStatus v2.0.0`


<p align="center">
  <img src="Images/EnemyStatus_UI.png" width="700">
</p>

<p align="center">
  <img src="Images/Setting_UI.png" width="700">
</p>

<p align="center">
  <img src="Images/HPControlForm_UI.png" width="700">
</p>

---

## 概要

LiveSplit用のEnemy情報表示コンポーネントです。

各Segmentごとに敵情報を設定し、LiveSplit上に表示できます。

---

## コンポーネント追加方法

`LiveSplit.EnemyStatus.dll`を`LiveSplit`の`Components`フォルダ内に入れてからLiveSplitを起動してください。  
`Layout Editor` > `"+"` > `"Information"` > `"EnemyStatus"`を選択するとコンポーネントが追加されます。

---

## 敵データの設定方法

`Layout Editor` > `"Layout"`に`"EnemyStatus"`のタブが追加されます。  
ここでステータスやフォント、位置の設定を行います。

### Display

<p align="center">
  <img src="Images/Setting_README_01.png" width="700">
</p>

- `Display Mode`：表示する区間数を指定します。
  - `Current Only`だと現在の区間のみ表示
  - `Multiple Splits`だと複数区間の表示
- `Visible Splits`：複数区間の際に表示する区間数を設定します。
- `Segment`：どの区間かを指定します。
- `Row 1`：どの敵の何を表示するか設定します。
  - `Enemy` ： 情報を表示したい敵を選択してください。
  - `Contents` ： 選択した敵の何を表示したいかを選択してください。
  - `Comment_No.` : 上記の`Contents`で`Comment`を選択した場合に選択出来るようになります。
                    `Comment 1`を選択すれば、選択した敵の`Comment 1`を表示します。
- `Row 2`：2行目に表示するものを選択します。
- `Row 3`：3行目に表示するものを選択します。
- `Row 4`：4行目に表示するものを選択します。

### Data

<p align="center">
  <img src="Images/Setting_README_02.png" width="700">
</p>

- `Enemy Select`：編集する敵を選択します。
  - `Add Enemy`：敵を追加します。
    押すと、`Enemy Select`に`Enemy2`以降が追加されます。
- `Name`：敵の名前を入力します。
- `Lv`：敵のLvを入力します。
- `HP`：敵のHPを入力します。
- `Comment`：編集するコメントを選択します。
  - `Add Comment`：コメントを追加します。
    押すと、`Comment`に`Comment2`以降が追加されます。
- `Comment Text`：選択しているコメントの内容を入力します。
- `Icon`：敵のアイコン画像名が表示されます。
  - 表示されるファイル名は`親フォルダ\ファイル名`ですが、内部ではフルパスで取得されています。
  - `Browse...`：アイコンに使用する画像ファイルを選択します。


### Appearance

<p align="center">
  <img src="Images/Setting_README_03.png" width="700">
</p>

- `Font` : フォントを設定します。
- `Name Font Size`と`Lv/HP Size`で敵名のフォントサイズや、Lv.とHPのフォントサイズを指定します。
- `Name X`などのXがある物は、敵名やLvなどの文字のX座標指定に使います。
  - 作成者としては、**Name X=229**、**Lv Column X=245**、**HP Column X=515**が使いやすいと思っています。
- `Icon Size`はアイコンのサイズです。下の`Row Gap`(行の高さ)と組み合わせて調整します。
- `Name Color`と`Lv./HP Color`は敵名やLv.やHPなどの文字色の設定です。
- `Text Outline`は文字の縁取りです。

### 操作方法

<p align="center">
  <img src="Images/HPControlForm_UI.png" width="700">
</p>

- `Control`内にある`HP Control`を起動
  - デフォルト設定では画面中央に出てきます。
  - ウィンドウの位置を変えて閉じた場合、LiveSplitを再起動するまでは前回位置で開きます。
- 画像の`ハート`は敵の名前です。
  - どの敵を操作するかを選択します。
- `－`押下後、隣のテキストボックスに値を入力してEnterキーを押下すると現在HPを減らします(ダメージ反映)
  - テンキーの`-`がショートカットキーとなっています。
- `＋`押下後、隣のテキストボックスに値を入力してEnterキーを押下すると現在HPを増やします(回復された時など)
  - テンキーの`+`がショートカットキーとなっています。
- `全回復`は、残りHPを最大HPに戻す機能です。(敵がHP全回復行動を使った場合、部位復活に使います。)
- `N%回復`は、左のテキストに「50」と入力してボタンを押下すると、最大HPの50%が残りHPに加算されます。
> `頭`はEnemy2の操作、`右腕(青)`はEnemy3の操作、`左腕(赤)`はEnemy4の操作となります。

### 仕様について

 - 「N%回復」を押下時、小数点以下は切り捨てとなります。
 - HP Controlは常に最前面に表示されます。
 - HP Controlのウィンドウ位置は、LiveSplitを終了するまで記憶されます。
  - LiveSplitを再起動した場合は、再び画面中央から表示されます。
 - Splitファイルを切り替えると現在のSplitが表示されますが、HPやコメントは別のSplitファイルのままです。
 - Splitファイル切り替え直後、Segment 1が一時的に表示されない場合があります。
  - Layoutファイル切り替えを行い、再起動することで正常に表示されます。
 - Segmentの追加や削除を行った場合は、以下の手順でLayout Settingsに反映される。
  1. Edit Layoutを一度開き、何もせずにOKまたはCancelを押す。
  2. 再びEdit Layoutを開く。
  

## 今後改良するかもしれない物

今後、以下の機能を追加・変更する可能性があります。

- LvとHPのフォント色を個別に変更できるようにする。
- Commentのフォント色を変更できるようにする。
- 同梱可能なフォントに適したものがあれば、デフォルトフォントとして採用する。
- Multiple Splits表示をスクロール可能にする。

---

## 連絡先

伯爵  
X：[伯爵(@fire100_pad)さん/X](https://x.com/fire100_pad)

不具合報告・要望等はこちらまでお願いします。  
ただし必ずしも対応するとは限りません。

---

## 著作権と利用について

本コンポーネントの製作者は**伯爵**であり、製作者が独自に作成したソースコード等の著作権は製作者に帰属します。
本コンポーネントはフリーソフトです。
本コンポーネントの利用により何らかの損害等が発生しても、製作者は責任を負いません。
本コンポーネントの無断での再配布、転載は禁止します。  
### ハートアイコンについて
HP表示のハートアイコンには Bootstrap Iconsの `suit-heart-fill` を使用しています。  
アイコン: `suit-heart-fill`
配布元: [Bootstrap Icons - suit-heart-fill](https://icons.getbootstrap.com/icons/suit-heart-fill/)
ライセンス: MIT License
Copyright: The Bootstrap Authors



## 更新履歴

### 2026/08/23 v2.0.0

- Layout Settings
  - どのEnemyの何を表示するかを選択できるように改良
  - Row1～Row4に分けることで、Row1にEnemy1以外を設定出来るように改良。
  - Commentの入力と追加を実装。
- HP Control
  - HPControlFormの操作対象を2体から4体に変更。
- バグ修正
  - Split追加・削除した際にLayout Settings側で前後のSegmentの情報が表示される問題を修正
    - **仕様上、Edit Layoutを一度開き、何もせずにOKまたはCancelを押してから、Edit Layoutを開きなおす必要がある。**
- その他
  - int型からlong型へ変更
    - HPが2,147,483,647以上でも対応可能。


### 2026/08/15 v1.1.0

- テンキーで「＋ / －」を切り替えられるように改良
- N%回復機能を実装
- HP Controlを常に最前面へ表示するように改良
- HP Controlの前回ウィンドウ位置を記憶

### 2026/08/13 v1.0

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

