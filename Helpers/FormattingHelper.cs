using System.Collections.Generic;
using System.Windows.Media;

namespace Notatniczex.Helpers
{
	// klasa pomocnicza zbierająca dane wykorzystywane podczas formatowania tekstu
	public static class FormattingHelper
	{
		// przygotowanie listy rozmiarów czcionki do wyboru na pasku narzędzi
		public static List<double> PrepareFontsSize()
		{
			return new List<double> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 72 };
		}

		// przygotowanie słownika z nazwami kolorów oraz odpowiadającymi im wartościami
		public static Dictionary<string, Color> PrepareColors()
		{
			return new Dictionary<string, Color>
			{
				{ "Czarny", Colors.Black },
				{ "Czerwony", Colors.Red },
				{ "Zielony", Colors.Green },
				{ "Niebieski", Colors.Blue },
				{ "Żółty", Colors.Goldenrod },
				{ "Fioletowy", Colors.Purple },
				{ "Pomarańczowy", Colors.OrangeRed },
				{ "Szary", Colors.Gray },
				{ "Biały", Colors.White }
			};
		}
	}
}
