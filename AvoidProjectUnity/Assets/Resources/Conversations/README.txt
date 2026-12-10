Conversation Data README

1. 概要

このフォルダでは、会話データをJSON形式で管理する。
1つの会話につき1つのJSONファイルを作成する。
JSONファイル名は m_conversationID と一致させる。
各IDは対応するマスターデータや管理データを参照する。


2. フォルダ構成

Resources/
└── Conversations/
    ├── Main/
    │   ├── 100.json
    │   └── 101.json
    ├── Sub/
    │   └── 200.json
    └── Event/
        └── 300.json

Main   メインストーリー（チュートリアル）

Sub　　ベースシーンでの会話　敵との会話





3. ID一覧

ID名 参照先・役割

m_conversationID       会話データを識別するID

m_textID               セリフのテキストデータを参照するID

m_charaID              セリフを話すキャラクターを識別するID

m_eventID              会話中に実行するイベントを識別するID

m_leftChara.m_charaID  左側に表示するキャラクターのID

m_rightChara.m_charaID 右側に表示するキャラクターのID

m_expressionID         キャラクターのSprite差分を識別する番号


4. Enum一覧

CharaViewType

0: None 表示状態を変更しない

1: Hide キャラクターを非表示にする

2: Show キャラクターを表示する


5. JSON作成ルール

IDは対応する管理データに登録されている値を使用する。
存在しないIDを指定しない。
None の場合はキャラクター表示を変更しない。
Hide の場合は対象の表示枠を非表示にする。
Show の場合は指定したキャラクターとSprite差分を表示する。
JSONのファイル名と m_conversationID を一致させる。


6. 注意事項

JSONはUTF-8で保存する。
標準JSONではコメントアウトを使用できない。
Enumは数値で記述する（JsonUtility使用時）。
JSONの項目名はC#のデータクラスと一致させる。