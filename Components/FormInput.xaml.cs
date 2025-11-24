namespace AnketaFinal.Components;

public partial class FormInput : ContentView
{
    public static readonly BindableProperty LabelProperty = 
        BindableProperty.Create(nameof(Label), typeof(string), typeof(FormInput), string.Empty);
    
    public static readonly BindableProperty ValueProperty = 
        BindableProperty.Create(nameof(Value), typeof(string), typeof(FormInput), string.Empty, 
            BindingMode.TwoWay);
    
    public static readonly BindableProperty PlaceholderProperty = 
        BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(FormInput), string.Empty);

    public FormInput()
    {
        InitializeComponent();
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }
}