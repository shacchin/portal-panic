---
status: 完了
started: 2026-11-30
completed: 2026-11-30
---

# 結果のシェアボタン

## 目的

結果画面からスコアを X（Twitter）に投稿できるようにし、遊んだ人がゲームを広めやすくする。

## 仕様

- 結果画面の RETRY / TITLE と並べて `SHARE` ボタンを置く（`Choices Root` の子にして、演出が終わってから一緒に出す）
- 押すと新しいタブで X の投稿画面（`https://twitter.com/intent/tweet`）を開く。本文・URL・ハッシュタグは入力済みにし、投稿するかはプレイヤーが決める
  - 本文: `I scored 1200 points in PORTAL PANIC!`（シーンでの設定。スクリプトの初期値は、事故の回数と最大コンボも入れた長い文）
    - `{score}` `{accidents}` `{combo}` `{time}` を、このプレイの値に置き換える。文はインスペクターで変えられる
  - URL: `https://shacchin.itch.io/portal-panic`（インスペクターで設定）
  - ハッシュタグ: `GameOff` と `portalpanic`（インスペクターでカンマ区切りにする。`#` は付けない）
- ゲームは止めたまま。シェアしたあとも RETRY / TITLE をそのまま選べる

## 決定事項

- WebGL では `Application.OpenURL` を使わず、`.jslib`（ブラウザで動く JS）で `window.open` を呼ぶ（11/30）
  - 理由: Unity はクリックを次のフレームでまとめて処理するので、そこからタブを開くとブラウザに「クリックによるものではない」と見なされ、ポップアップブロックされることがある
  - ボタンを押し下げた時点（`OnPointerDown`）で「次に指を離したらタブを開く」処理をブラウザに登録する。タブはブラウザの pointerup の処理の中で開くので、ブロックされない
  - `.jslib` は JS なので「ネイティブプラグインは使わない」の制約には当たらない
- エディタ（と WebGL 以外）では、クリックで `Application.OpenURL` を呼ぶ（確認用）
- 本文は英語にする（ゲーム内の表記が英語で、海外のジャム参加者にも読まれるため）

## 関連ファイル

- `Assets/_Project/Scripts/ShareButton.cs`
- `Assets/_Project/Plugins/WebGL/Share.jslib`
- `Assets/_Project/Scripts/GameManager.cs`（スコア・事故の回数・最大コンボ・プレイ時間を読む）

## 未決・TODO

- [ ] WebGL ビルド（itch.io の iframe の中）でタブが開くか確かめる

## 実装メモ

- 変更: `ShareButton` が投稿画面の URL を組み立てて開く。WebGL では `Share.jslib` の `OpenUrlOnPointerUp` を呼び、それ以外では `Application.OpenURL` を呼ぶ（`#if UNITY_WEBGL && !UNITY_EDITOR` で切り替える）
- 設計判断: Button の On Click ではなく `IPointerDownHandler` / `IPointerClickHandler` で受ける。WebGL では押し下げた時点で登録しないと、ブラウザの pointerup に間に合わないため
- 設計判断: 本文に入れる値は `GameUI` を通さず、`GameManager` から直接読む（結果画面が出たあとは値が変わらないため）
- 注意点: Button の On Click は空にする。RETRY を複製して作ると、リトライの呼び出しが残る
- 注意点: WebGL では、押し下げたあと指をボタンの外で離してもタブが開く（登録した処理は、離した場所を見ないため）
- 注意点: `Share.jslib` は WebGL ビルドでしか読み込まれないので、jslib の誤りはエディタでは分からない
- 動作確認: ユーザーが確認して OK を出した（11/30）。itch.io 上（iframe の中）でタブが開くかは未確認
