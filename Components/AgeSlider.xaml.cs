namespace AnketaFinal.Components;

public partial class AgeSlider : ContentView
{
    public static readonly BindableProperty ValueProperty = 
        BindableProperty.Create(nameof(Value), typeof(int), typeof(AgeSlider), 20, 
            BindingMode.TwoWay);

    public AgeSlider()
    {
        InitializeComponent();
    }

    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private void OnAgeChanged(object sender, ValueChangedEventArgs e)
    {
        Value = (int)e.NewValue;
        AgeLabel.Text = $"Возраст: {Value}";
    }
}