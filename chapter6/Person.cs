namespace Demo.Chapter6;

public class FieldProperty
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
                Console.WriteLine("学校名称不能为空");
            }
            else
            {
                _school = value;
            }
        }
    }

    public static void m()
    {
        //属性和方法调用不允许作为ref/out参数传递，字段可以
        FieldProperty p = new FieldProperty();
        FieldProperty p2 = new();
        var p3 = new FieldProperty();

    }

    
}