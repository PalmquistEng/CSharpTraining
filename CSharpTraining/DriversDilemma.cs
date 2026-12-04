namespace CsharpTraining;
using System.Globalization;


public struct Output
{
    public string PossibleYesNo { get; set; }
    public int Speed { get; set; }
}

public struct SpeedFuelEfficiency
{
    public int Speed { get; set; } // miles per hour
    public double FuelEfficiency { get; set; } // miles per gallon
}

public struct Input
{
    public double TankCapacityC { get; set; } // gallons
    public double RateOfFuelLeakX { get; set; } // gallons per hour
    public double DistanceM { get; set; } // miles to the next gas station

    public SpeedFuelEfficiency[] FuelEfficiencySpeeds { get; set; }
}

public static class DriversDilemma
{
    private const double MinGasRemaining = 0.000001;
    
    public static Input ConvertTextInputToStructInput(string textInput)
    {
        Input inputData = new Input();

        string[] inputLines = textInput.Split("\n");
        SpeedFuelEfficiency[] fuelEfficiencyAtSpeed = new SpeedFuelEfficiency[inputLines.Length-1];

        for (int i = 0; i < inputLines.Length; i++)
        {
            string[] items = inputLines[i].Split(' ');
            CultureInfo usCulture = CultureInfo.CreateSpecificCulture("en-US"); // text input with decimal point
            
            if (i == 0)
            {
                inputData.TankCapacityC = double.Parse(items[0], usCulture);
                inputData.RateOfFuelLeakX = double.Parse(items[1], usCulture);
                inputData.DistanceM = double.Parse(items[2], usCulture);
            }
            else
            {
                fuelEfficiencyAtSpeed[i-1].Speed =  int.Parse(items[0]);
                fuelEfficiencyAtSpeed[i-1].FuelEfficiency = double.Parse(items[1], usCulture);
            }
        }
        inputData.FuelEfficiencySpeeds = fuelEfficiencyAtSpeed;
        
        return inputData;
    }

    public static Output CanDriverReachGasStation(Input inputData)
    {
        int highestSpeed = 0;
        
        foreach (SpeedFuelEfficiency fuelEfficiencySpeed in inputData.FuelEfficiencySpeeds)
        {
            double travelTimeHours = inputData.DistanceM / fuelEfficiencySpeed.Speed;
            double leakedFuel = inputData.RateOfFuelLeakX * travelTimeHours;
            double requiredFuel = inputData.DistanceM / fuelEfficiencySpeed.FuelEfficiency;
            double totalFuelConsumption = leakedFuel + requiredFuel;
            double availableFuel = inputData.TankCapacityC / 2;

            if ((availableFuel - totalFuelConsumption) > MinGasRemaining)
                highestSpeed = fuelEfficiencySpeed.Speed;
        }
        if (highestSpeed > 0)
            return new Output() { PossibleYesNo = "YES", Speed = highestSpeed };
        
        return new Output() { PossibleYesNo = "NO", Speed = 0 };
    }

    public static void TestDriversDilemma()
    {
        string testInput = 
            "18 0.5 160\n" + 
            "55 22.0\n" +
            "60 21.3\n" +
            "65 20.2\n" +
            "70 18.3\n" +
            "75 16.9\n" +
            "80 15.8";
                
        Input input = ConvertTextInputToStructInput(testInput);
        Output output = CanDriverReachGasStation(input);
        
        if (output.Speed > 0)
            Console.WriteLine(output.PossibleYesNo + " " + output.Speed);
        else
            Console.WriteLine(output.PossibleYesNo);
    }


}