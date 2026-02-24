// See https://aka.ms/new-console-template for more information
public class Parent
{
	public virtual void run()
	{
			Console.WriteLine("Parent is running lljflkajfoi.");

	}
}

public class Child : Parent
{
	public override void run()
	{
			Console.WriteLine("Child is running. and walking");
	}
}

public class Program
{
	public static void Main(string[] args)
	{
		Parent parent = new Child();
		parent.run(); // Output: Parent is running.
		Child child = new Child();
		child.run(); // Output: Child is running.
	}
}
