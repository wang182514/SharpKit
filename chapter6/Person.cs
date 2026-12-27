namespace Demo.Chapter6;

public class Person
{

    //私有字段下划线开头 作用：保存原始数据
    // 直接读写字段会绕过校 验、逻辑，所以规范上尽量不公开 public 字段
    private int _age;
    public int Age
    {
        get
        {
            return _age;
        }
        set
        {
            //可以加校验，value是set访问器的隐含参数，表示要设置的值
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException("年龄不能为负数");
            }
            _age = value;
        }
    }

    // { get; set; }：可读可写
    // { get; }：只读（构造函数里赋值）
    // { get; private set; }：外部只读，类内部可以修改
    // init：C# 9+，只能在对象初始化时赋值：`public int Id { get; init; }`

    private string _name;
    
    //自动实现属性
    public string Gender { get; set; } = "default";

    //表达体属性
    public bool IsAdult => Age >= 18;

    private string? _province;
    public string Province
    {
        get =>_province;
        set => _province = value;
    }
    private string? _school;
    public string? School
    {
        get => _school;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                // Console.WriteLine("学校名称不能为空");
                throw new ArgumentNullException("学校名称不能为空");
            }
            else
            {
                _school = value;
            }
        }
    }

    //构造函数
    public Person()
    {
        _age = 18;
        _name = "张三";
        _province = "广东";
        _school = "中山大学";
        
    }
    //不同的构造函数，根据传入参数不同，初始化对象的方式也不同
        public Person(int age, string name)
    {
        _age = age;
        _name = name;
        _province = "广东";
        _school = "中山大学";
    }
    //构造函数链，调用另一个构造函数，避免重复代码
    //通常采用的方式是：参数最少的构造函数调用参数最多的构造函数，然后为未知参数设定默认值
    public Person(int age,string name,string province,string school) : this(age, name)
    {
        _province = province;
        _school = school;
    }


    public static void m()
    {
        //属性和方法调用不允许作为ref/out参数传递，字段可以
        Person p = new Person();
        Person p2 = new();
        var p3 = new Person();

    }

    
}