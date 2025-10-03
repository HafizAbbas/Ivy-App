using Ivy;
using Ivy.Components;

class HelloWorld : Component
{
    public override Element Render()
    {
        return new Text("Hello, Ivy Framework!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        IvyApp.Run<HelloWorld>();
    }
}
