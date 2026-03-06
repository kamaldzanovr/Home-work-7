using System;
using System.Collections.Generic;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void On() => Console.WriteLine("Свет включен");
    public void Off() => Console.WriteLine("Свет выключен");
}

public class Thermostat
{
    private int _temp = 20;
    public void SetTemperature(int t) { _temp = t; Console.WriteLine($"Температура: {_temp}°C"); }
    public int GetTemperature() => _temp;
}