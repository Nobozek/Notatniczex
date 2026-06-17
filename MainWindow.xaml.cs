using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.Win32;
using Notatniczex.Helpers;
using Notatniczex.Services;

namespace Notatniczex
{
	// główne okno aplikacji odpowiadające za edycję i formatowanie notatek
	public partial class MainWindow : Window
	{
		// ścieżka do aktualnie otwartego pliku, brak wartości oznacza nowy, niezapisany dokument
		private string? filePath = null;

		// flaga pomagająca uniknąć zapętlenia podczas odświeżania stanu paska narzędzi
		private bool updateLock = false;

		public MainWindow()
		{
			InitializeComponent();
			LoadFormattingLists();
		}

		// wypełnianie kontrolek paska narzędzi dostępnymi opcjami formatowania
		private void LoadFormattingLists()
		{
			foreach (var family in Fonts.SystemFontFamilies)
			{
				FontsList.Items.Add(family.Source);
			}
			FontsList.SelectedItem = "Segoe UI";

			foreach (var size in FormattingHelper.PrepareFontsSize())
			{
				FontSizeList.Items.Add(size);
			}
			FontSizeList.SelectedItem = 14.0;

			foreach (var color in FormattingHelper.PrepareColors())
			{
				ForegroundColourList.Items.Add(color.Key);
			}
			ForegroundColourList.SelectedItem = "Czarny";
		}

		// czyszczenie edytora i rozpoczynanie pracy nad nowym dokumentem
		private void NewDocument_Click(object sender, RoutedEventArgs e)
		{
			TextEditor.Document.Blocks.Clear();
			TextEditor.Document.Blocks.Add(new Paragraph());
			filePath = null;
			LabelStatus.Text = "Nowy dokument";
		}

		// wybieranie pliku z dysku i wczytywanie jego treści do edytora
		private void OpenDocument_Click(object sender, RoutedEventArgs e)
		{
			var window = new OpenFileDialog
			{
				Filter = "Dokument tekstowy (*.rtf)|*.rtf|Plik tekstowy (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*"
			};

			if (window.ShowDialog() == true)
			{
				try
				{
					FileHandling.LoadDocument(TextEditor.Document, window.FileName);
					filePath = window.FileName;
					LabelStatus.Text = "Wczytano: " + window.FileName;
				}
				catch (Exception error)
				{
					MessageBox.Show("Nie udało się wczytać pliku.\n" + error.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		// zapisywanie dokumentu w aktualnej lokalizacji albo przejście do wyboru nowej, gdy plik jeszcze nie istnieje
		private void SaveDocument_Click(object sender, RoutedEventArgs e)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				SaveAs_Click(sender, e);
				return;
			}

			SaveDocumentToFile(filePath);
		}

		// wybieranie lokalizacji i nazwy pliku, a następnie zapisywanie do niego dokumentu
		private void SaveAs_Click(object sender, RoutedEventArgs e)
		{
			var window = new SaveFileDialog
			{
				Filter = "Dokument tekstowy (*.rtf)|*.rtf|Plik tekstowy (*.txt)|*.txt",
				FileName = "Notatka"
			};

			if (window.ShowDialog() == true)
			{
				SaveDocumentToFile(window.FileName);
			}
		}

		// wspólna logika zapisu, wykorzystywana zarówno przy "Zapisz", jak i "Zapisz jako"
		private void SaveDocumentToFile(string filePath)
		{
			try
			{
				FileHandling.SaveDocument(TextEditor.Document, filePath);
				filePath = filePath;
				LabelStatus.Text = "Zapisano: " + filePath;
			}
			catch (Exception error)
			{
				MessageBox.Show("Nie udało się zapisać pliku.\n" + error.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		// zamykanie okna, a wraz z nim całej aplikacji
		private void Close_Click(object sender, RoutedEventArgs e)
		{
			Close();
		}

		// zmiana czcionki dla zaznaczonego fragmentu tekstu
		private void FontFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (updateLock || FontsList.SelectedItem == null)
				return;

			var fontName = FontsList.SelectedItem.ToString();
			TextEditor.Selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(fontName));
		}

		// zmiana rozmiaru czcionki dla zaznaczonego fragmentu tekstu
		private void FontSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (updateLock || FontSizeList.SelectedItem == null)
				return;

			var size = (double)FontSizeList.SelectedItem;
			TextEditor.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, size);
		}

		// przełączanie pogrubienia dla zaznaczonego fragmentu tekstu
		private void Bold_Click(object sender, RoutedEventArgs e)
		{
			var weight = Bold.IsChecked == true ? FontWeights.Bold : FontWeights.Normal;
			TextEditor.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, weight);
		}

		// przełączanie kursywy dla zaznaczonego fragmentu tekstu
		private void Italic_Click(object sender, RoutedEventArgs e)
		{
			var style = Italic.IsChecked == true ? FontStyles.Italic : FontStyles.Normal;
			TextEditor.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, style);
		}

		// przełączanie podkreślenia dla zaznaczonego fragmentu tekstu
		private void Underline_Click(object sender, RoutedEventArgs e)
		{
			if (Underline.IsChecked == true)
			{
				TextEditor.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
			}
			else
			{
				TextEditor.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, new TextDecorationCollection());
			}
		}

		// zmiana koloru tekstu dla zaznaczonego fragmentu
		private void ForegroundColour_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (updateLock || ForegroundColourList.SelectedItem == null) return;

			var colorName = ForegroundColourList.SelectedItem.ToString();
			var colors = FormattingHelper.PrepareColors();

			if (colors.TryGetValue(colorName, out var color))
			{
				TextEditor.Selection.ApplyPropertyValue(TextElement.ForegroundProperty, new SolidColorBrush(color));
			}
		}

		// odświeżanie stanu paska narzędzi w zależności od formatowania w miejscu kursora lub zaznaczenia
		private void TextSelectionChanged(object sender, RoutedEventArgs e)
		{
			updateLock = true;

			var fontName = TextEditor.Selection.GetPropertyValue(TextElement.FontFamilyProperty);
			if (fontName is FontFamily rodzinaCzcionek)
			{
				FontsList.SelectedItem = rodzinaCzcionek.Source;
			}

			var size = TextEditor.Selection.GetPropertyValue(TextElement.FontSizeProperty);
			if (size is double wartoscRozmiaru)
			{
				FontSizeList.SelectedItem = wartoscRozmiaru;
			}

			var weight = TextEditor.Selection.GetPropertyValue(TextElement.FontWeightProperty);
			Bold.IsChecked = weight is FontWeight wartoscWagi && wartoscWagi == FontWeights.Bold;

			var style = TextEditor.Selection.GetPropertyValue(TextElement.FontStyleProperty);
			Italic.IsChecked = style is FontStyle wartoscStylu && wartoscStylu == FontStyles.Italic;

			var decorations = TextEditor.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
			Underline.IsChecked = decorations is TextDecorationCollection kolekcja && kolekcja.Count > 0;

			updateLock = false;
		}
	}
}
