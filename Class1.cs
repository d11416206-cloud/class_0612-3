using System;

public class Print
{
	public static string str = "";
	public void printNum()
	{
        Lock (this)
        {
            for (int i = 1; i < = 5; i++)
            {
                str += Thread.CurrentThread.Name + "[" + i + "]\n";
                Thread.Sleep(new Random().Next(5, 50));
            }
            str += "\n";
        }
        
    }
    
    }
	
}
