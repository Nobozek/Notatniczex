using System.IO;
using System.Windows;
using System.Windows.Documents;

namespace Notatniczex.Services
{
	// klasa odpowiadająca za wczytywanie i zapisywanie treści notatnika na dysku
	public static class FileHandling
	{
		// wczytywanie zawartości pliku do podanego dokumentu
		public static void LoadDocument(FlowDocument document, string path)
		{
			var range = new TextRange(document.ContentStart, document.ContentEnd);

			using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				if (path.ToLower().EndsWith(".rtf"))
				{
					range.Load(stream, DataFormats.Rtf);
				}
				else
				{
					range.Load(stream, DataFormats.Text);
				}
			}
		}

		// zapisywanie zawartości dokumentu do pliku pod wskazaną ścieżką
		public static void SaveDocument(FlowDocument document, string path)
		{
			var range = new TextRange(document.ContentStart, document.ContentEnd);

			using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
			{
				if (path.ToLower().EndsWith(".rtf"))
				{
					range.Save(stream, DataFormats.Rtf);
				}
				else
				{
					range.Save(stream, DataFormats.Text);
				}
			}
		}
	}
}
