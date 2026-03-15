using System;

namespace LS_3;

public class Circle
{
    double _radius;
    double pi = 3.14;
    public Circle(double radius)
    {
        _radius = radius;
    }
    public Circle()
    {
        
    }
    public void SetRadius(double r)
    {
        _radius = r;
    }
    public double GetRadius()
    {
        return _radius;
    }
    public double GetArea()
    {
        return pi * _radius * _radius;
    }
    public double GetDiameter()
    {
        return _radius * 2;
    }
    public double GetCircumference()
    {
        return 2 * pi * _radius;
    }
}
