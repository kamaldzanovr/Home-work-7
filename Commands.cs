public class LightOnCommand : ICommand
{
    private Light _light;
    public LightOnCommand(Light light) => _light = light;
    public void Execute() => _light.On();
    public void Undo() => _light.Off();
}

public class TempChangeCommand : ICommand
{
    private Thermostat _thermostat;
    private int _prevTemp;
    private int _newTemp;

    public byte? Priority { get; set; }

    public TempChangeCommand(Thermostat t, int newT) 
    { 
        _thermostat = t; 
        _newTemp = newT; 
    }

    public void Execute() 
    { 
        _prevTemp = _thermostat.GetTemperature(); 
        _thermostat.SetTemperature(_newTemp); 
    }
    public void Undo() => _thermostat.SetTemperature(_prevTemp);
}