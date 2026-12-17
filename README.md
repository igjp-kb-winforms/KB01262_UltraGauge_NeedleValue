# UltraGauge 値を更新して針の位置を動かす

UltraGauge (RadialGauge) の針の位置を、ボタンのクリックで動かすサンプルです。
針は、ゲージのスケール上のマーカーの `Value` プロパティで位置が決まります。
このサンプルでは、ボタンをクリックするたびにマーカーの `Value` を 1 増やし、100 に達したら 0 に戻しています。

詳しい解説は、KB 記事「[UltraGauge 値を更新して針の位置を動かす](https://kb.jp.infragistics.com/?p=1262)」を参照してください。

## ポイント

- [Form1.cs](UltraGaugeNeedle/Form1.cs): `button1_Click` で `RadialGauge` の `Scales[0].Markers[0].Value` を更新しています。

## 実行方法

Visual Studio でソリューション `UltraGaugeNeedle.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.5 です。
Infragistics Windows Forms v19.1 のアセンブリ (`Infragistics4.*.v19.1`) への参照が必要です。サンプルには含まれていないため、該当する版の製品をインストールするか、参照を設定し直してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
