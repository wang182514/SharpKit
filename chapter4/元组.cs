namespace SharpKit.Chapter4;

public class Tuple
{
    public static void m()
    {
        //声明具名元组
        (string name,int age,string hobby) person = ("王涛", 24, "play game");
        Console.WriteLine($"name:{person.name},age:{person.age},hobby:{person.hobby}");

        var person2 = (name:"王涛", age:24, hobby:"play game");

        var person3 = ("王涛", 24, "play game");

        string name =  "lyt";
        int age = 24;
        string hobby = "study";
        var person4 = (name, age, hobby);
        //通过变量名推断元组项名称
        Console.WriteLine($"name:{person4.name},age:{person4.age},hobby:{person4.hobby}");
        

    }
}
