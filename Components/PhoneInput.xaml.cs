namespace AnketaFinal.Components;

public partial class PhoneInput : ContentView
{
    public static readonly BindableProperty ValueProperty = 
        BindableProperty.Create(nameof(Value), typeof(string), typeof(PhoneInput), string.Empty, 
            BindingMode.TwoWay);
    
    public static readonly BindableProperty TextColorProperty = 
        BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(PhoneInput), Colors.Red);
    
    public static readonly BindableProperty CounterTextProperty = 
        BindableProperty.Create(nameof(CounterText), typeof(string), typeof(PhoneInput), "0/11 символов");

    public PhoneInput()
    {
        InitializeComponent();
    }

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    public string CounterText
    {
        get => (string)GetValue(CounterTextProperty);
        set => SetValue(CounterTextProperty, value);
    }
}