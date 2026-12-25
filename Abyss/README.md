# ABYSS | Pinball Survivor

深海のピンボール台で敵の目を狙う、横画面用の新規 Unity プロジェクト。ゲーム表示は英語。リポジトリ直下の index.html と Build は従来版。新作のファイルはすべて Abyss 内にある。

## 手元で開く

1. Unity Hub でサインイン。ライセンスを求められたら Preferences → Licenses → Add で契約に応じて有効化する。Personal の対象者は Get a free personal license を選ぶ。すでに有効なら操作不要。
2. Installs → Install Editor または Unity Download Archive から Unity 6.0 LTS 6000.0.62f1 を選び、Web Build Support を追加。既存の Editor には歯車 → Add modules から追加できる。このバージョンはプロジェクトの指定値。クラウドには Editor、Hub、ライセンスファイル、WebGL モジュールが見つからず Editor では起動していない。
3. unity/tidal ブランチを取得し、Hub → Projects → Add project from disk でこの Abyss フォルダを開く。初回に不足する既定設定、Library と一部の meta が生成される。Edit → Project Settings → Player → Other Settings で Active Input Handling は Input Manager (Old) または Both を使用。API Compatibility は .NET Standard 2.1。
4. Assets/Abyss.unity を開き Game を横長にして Play。シーンを復旧する場合のみ Abyss → Create editable table で既定の台を別シーンに生成できる。このメニューはビルド対象を新しいシーンに差し替える。

## 操作

- Enter または START DIVE で開始。Space / ↓ を押して離すと発射。長押しで強くなる。画面の FIRE は最大出力。
- A / D、← / → または画面左右を押す。球がフリッパーの根元寄りなら逆サイド、先端寄りなら同じ側に飛ぶ。左の緑レーンは回復、右の青はシールド。灰色は再使用待ち。外側の ! と中央の赤線は落下口。S は外側救済あり。
- W / ↑ または NUDGE で押し上げる。2 秒待つと再使用可能。P または PAUSE で停止。横持ちのスマホは左右同時押しに対応する設計。
- 撃破後は 1〜5、タップ、または A / D・左右で選んで Enter / Space / S / ↓。TAKE ALL はどれかを決定すると全取得。RETRY / Enter で初期状態に戻る。

## 現行版の確認と仕様

[公開 WebGL](https://takitata.github.io/pinball-survivor/) を Chromium でプレイ。960×600 で開始、左右操作、発射、HP 0 の GAME OVER を確認。844×390 のタッチ入力で「もう一度」→タイトル→開始→発射を確認。打ち返しを繰り返して最初の敵を撃破し、5 候補から選択後 1-2 に進んだ。タッチだけでの左右操作、終盤とボーナスは現行版では未確認。

初期 HP 130、シールド 0/50、攻撃 10。敵は初戦 HP 80、攻撃 10、次戦 110、13。発射待ちも約 10 秒ごとに攻撃。球を当てて敵 HP を削る。落下後は再発射。得点制なし、落下ダメージ、撃破時の 5 択と時折の 2 個・全取得、最終ステージでクリアは依頼者の説明を反映。

### 仮定と違い

- 表示から 5 戦 × 5 ステージと仮定。25 戦目は勝利時点で終了。新しい台に合わせて毎戦再発射し、HP・シールド・強化を持ち越す。再挑戦はタイトルを経ず直接開始。
- 落下は初期 HP の観測差から 13 と推定。シールドを先に消費。アウトレーン救済は外側のみダメージ無効。安全策として半径 30 内に約 2 秒滞留、55 秒連続飛行、盤外逸脱で無傷回収。長時間プレイでも発動する可能性がある。
- 強化の抽選率は通常 80%、2 個 15%、全取得 5%。現行の能力全種・レア度・敵別行動は未再現。新しい台向けに攻撃、補給、救済、左右レーン、装甲、シールド再使用、バンパー連動など 9 種から抽選。ARC はバンパー接触、LINK は 3 回ごとの追加ダメージ。敵の移動、後半の耐久・攻撃、反射と各数値は独自調整。原版の素材、音、コードを新作では使用していない。

## 編集

Scene の 2D と Gizmos を有効にし、Hierarchy の各 Fixture を選び F。原点は台の左上、右に X 正、下に Y 負。Rail と Left / Right は親が起点、子 End が終点。半径は Fixture.radius。Pearl はバンパー、Heal と Guard は通過センサー、Enemy は移動中心、Launch は発射位置。Enemy と Launch は各 1 個を維持し、End は点状パーツでも削除しない。変更は Play 再開時に反映。回転する腕はほぼ水平を基準に調整する。描画は Sonar.cs の Game ビュー専用で、装飾や警告線は固定座標。大幅な移動時は装飾も同ファイルで調整する。Abyss オブジェクトの Sonar でボーナス確率を変更可能。合計 100 以下にする。Dive.cs に物理と戦闘、Reef.cs に再生成用の初期配置がある。

## Web ビルド

File → Build Profiles → Add Build Profile → Web → Switch Profile。Scene List に Assets/Abyss.unity を入れる。Player Settings の Resolution and Presentation で WebGL Template に Abyss、既定サイズに 1100×700 を指定。簡易配信用は Publishing Settings の Compression Format を Disabled にし、Build And Run。出力先は Abyss/Builds/Web とし、元の公開版を上書きしない。スマホでは同じ信頼できる LAN 上で出力フォルダから python -m http.server 8080 を実行し、PC の LAN IP のポート 8080 を横画面で開く。終了は Ctrl+C。

## テスト範囲

.NET SDK 8.0.408 で dotnet run --project Tests を実行。記録は Tests/results.txt。Unity と共通の Dive / Reef を 240 Hz で計算。0 は発射のみで敗北。1〜14 は発射強度と打ち返し高さの組合せを変え、13 クリア・1 敗北。合計 528 発、2 秒未満の落下 2 回、強制回収 0 回。K は撃破、H はダメージ発生、D は落下数 / 発射数。報酬 1・2・5 個、重複選択防止も検証。Scene の手動編集はテスト用初期配置に自動反映されない。

新作の Unity でのコンパイル、シーン読込、描画、操作感、効果音、リトライ UI、Web ビルド、実機タッチは未検証。短い反復軌道や特定の入力での詰まりがないことまでは保証できない。手元で左右の狙い分け、同時タッチ、落下と救済、ポーズ、報酬、HP 0 → RETRY を確認すること。


## 台の再設計版 (Rebuild)

公開済み WebGL (`main`) は変更せず、編集用の Abyss を再設計した版。元の 5 ステージ × 5 戦、HP・シールド・撃破報酬・左右の補給レーン・ナッジを維持する。

- 台の上辺から外壁への接続を段階的な丸みのある形にし、外壁、誘導レール、左右のバンパー、フリッパーを中心 x=210 で鏡像配置。発射口だけは右側。Scene の 33 Fixture と Reef の既定位置を同期。
- フリッパーの根元と下側のガイドをつなげ、外側の落下口と中央の落下口を明示。発射の初速度を調整。球の半径、落下境界、救済範囲は Reef の定数で管理。
- レール描画は局所座標で直接回転するため、表示倍率や台のオフセットに左右される描画上の傾きの問題を避ける。筐体・レール・フリッパー・補給レーンの描画、敵の攻撃予告、被弾情報、ゲージ、操作ボタンの範囲を更新。
- 操作・戦闘の数値、報酬の種類と確率は従来仕様を維持した。方向入力と押下位置、報酬の選択済み候補スキップ、最終戦の表示・回収判定を修正。

### 確認状況

シーンの左右 15 組と中央 2 個の鏡像/中心配置、Reef のレールとフリッパー座標との一致を静的に確認した。物理計算を Python に移植した簡易診断では 0〜100% の発射強度 11 通りすべてが台の上部へ進み、内側のプレイ領域に入った。ただし C# の実行結果ではない。`Tests/Program.cs` に再設計用の位置・発射・落下救済・クリア状態の回帰チェックを追加した。

この環境に Unity Editor / CLI および .NET SDK がないため、新版のコンパイル、実際の Game ビューの表示、操作、音、難易度、ビルドは未検証。Unity 6000.0.62f1 で開き、Play と `dotnet run --project Tests` を実施してから公開ビルドを更新すること。旧 README のテスト記録は旧版についてのもの。
