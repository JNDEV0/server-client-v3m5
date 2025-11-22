using System.Text.Json;

class Program
{
    // Thresholds
    private const double TEMP_THRESHOLD = 30.0;
    private const double HUMIDITY_THRESHOLD = 80.0;
    private const int CO2_THRESHOLD = 1000;

    static async Task Main(String[] args)
    {
        var httpClient = new HttpClient();
        
        Console.WriteLine("Starting Sensor Monitor Client...");
        Console.WriteLine($"Thresholds: Temp > {TEMP_THRESHOLD}, Humidity > {HUMIDITY_THRESHOLD}, CO2 > {CO2_THRESHOLD}");

        while (true)
        {
            try
            {
                var response = await httpClient.GetStringAsync("http://localhost:5006/api/sensor");
                var sensorData = JsonSerializer.Deserialize<SensorData>(response, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (sensorData != null)
                {
                    Console.WriteLine($"[{DateTime.Now}] Temp: {sensorData.Temperature}C, Humidity: {sensorData.Humidity}%, CO2: {sensorData.CO2}ppm");

                    if (sensorData.Temperature > TEMP_THRESHOLD)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("ALARM: High Temperature detected!");
                        Console.ResetColor();
                    }

                    if (sensorData.Humidity > HUMIDITY_THRESHOLD)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("ALARM: High Humidity detected!");
                        Console.ResetColor();
                    }

                    if (sensorData.CO2 > CO2_THRESHOLD)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("ALARM: High CO2 levels detected!");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data: {ex.Message}");
            }

            await Task.Delay(5000); // Poll every 5 seconds
        }
    }
}

public class SensorData
{
    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public int CO2 { get; set; }
}
