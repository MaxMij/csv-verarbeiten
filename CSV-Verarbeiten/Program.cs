using ScottPlot;

List<double> xValues = new List<double>();
List<double> yValues = new List<double>();
ScottPlot.Plot myPlot = new();

// In Klammern den vollständigen Pfad als String angeben
string Path = @"C:\Users\maxmi\OneDrive\Dokumente\Lernatelier Projekt\CSV-Datei.csv";

if (File.Exists(Path))
{
    try
    {
        using (StreamReader reader = new StreamReader(Path))
        {
            Console.WriteLine(reader.ReadToEnd());
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ein Fehler ist aufgetreten: " + ex.Message);
    }
}
else
{
    Console.WriteLine("Die Datei wurde nicht gefunden: " + Path);
}

// Benutzer nach Anzahl der Wiederholungen fragen
Console.Write("Wie viele Punkte möchten Sie eintragen? ");
int wiederholungen;

while (!int.TryParse(Console.ReadLine(), out wiederholungen) || wiederholungen < 1)
{
    Console.WriteLine("Bitte geben Sie eine gültige, positive Zahl ein.");
    Console.Write("Wie viele Punkte möchten Sie eintragen? ");
}

for (int i = 1; i <= wiederholungen; i++)
{
    Console.WriteLine($"Punkt {i}:");

    Console.Write("Geben Sie den X-Wert für den Punkt ein: ");
    double dataX;
    while (!double.TryParse(Console.ReadLine(), out dataX))
    {
        Console.WriteLine("Ungültige Eingabe. Bitte geben Sie eine gültige Zahl ein.");
        Console.Write("Geben Sie den X-Wert für den Punkt ein: ");
    }

    Console.Write("Geben Sie den Y-Wert für den Punkt ein: ");
    double dataY;
    while (!double.TryParse(Console.ReadLine(), out dataY))
    {
        Console.WriteLine("Ungültige Eingabe. Bitte geben Sie eine gültige Zahl ein.");
        Console.Write("Geben Sie den Y-Wert für den Punkt ein: ");
    }


    xValues.Add(dataX);
    yValues.Add(dataY);
}

// Convert lists to arrays
double[] xArray = xValues.ToArray();
double[] yArray = yValues.ToArray();

// Add scatter plot to the plot
myPlot.Add.Scatter(xArray, yArray);

// Save the plot as a PNG file
string filePath = "Probe1.png";

myPlot.SavePng(filePath, 1920, 1080);

Console.WriteLine($"Diagramm wurde gespeichert unter: {filePath}");