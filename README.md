# XamDataChart – BubbleSeriesでラベルを表示させる方法

XamDataChart の BubbleSeries に、ラベルを表示するサンプルです。
バブルを描く `BubbleSeries` に重ねて、同じデータを使う `ScatterSeries` を追加し、その `MarkerTemplate` でラベルの `TextBlock` を表示します。ラベル用の `ScatterSeries` は、マーカーを透明にし、ヒットテストとツールチップを無効にしています。

詳しい解説は、KB 記事「[XamDataChart – BubbleSeriesでラベルを表示させる方法](https://kb.jp.infragistics.com/?p=7669)」を参照してください。

## ポイント

- [MainWindow.xaml](KB7669_SampleApp1/MainWindow.xaml): バブル用の `BubbleSeries` と、ラベル用の `ScatterSeries` (`MarkerTemplate` でラベルを表示) を、同じ `ItemsSource` と軸にバインドしています。
- [MainWindowViewModel.cs](KB7669_SampleApp1/MainWindowViewModel.cs): 乱数でバブルのサンプルデータを 10 件作ります。
- [BubbleDataPoint.cs](KB7669_SampleApp1/Model/BubbleDataPoint.cs): ラベル、半径、X、Y を持つデータクラスです。

## 実行方法

Visual Studio でソリューション `KB7669_SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows で、NuGet パッケージ `Infragistics.WPF`、`Infragistics.WPF.Charts`、`Infragistics.WPF.DataVisualization` 21.2.9 を使います。パッケージの復元には、Infragistics の NuGet フィードが必要です。`dotnet build` でビルドできることを確認しています。作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
