namespace AnketaFinal;

public partial class MainPage : ContentPage
{
    private Models.FormData formData = new();

    public MainPage()
    {
        InitializeComponent();
        
        PhoneInput.PropertyChanged += OnPhoneInputChanged!;
        AgreeSwitch.Toggled += OnAgreeToggled!;
        
        SubmitButton.Clicked += OnSubmitClicked!;

        UpdateSubmitButton();
    }

    private void OnPhoneInputChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Components.PhoneInput.Value))
        {
            var phone = PhoneInput.Value;
            
            PhoneInput.CounterText = $"{phone.Length}/11 символов";

            PhoneInput.TextColor = phone.Length == 11 ? Colors.Green : Colors.Red;
        }
    }

    private void OnAgeChanged(object sender, ValueChangedEventArgs e)
    {
        formData.Age = AgeInput.Value;
    }

    private void OnAgreeToggled(object sender, ToggledEventArgs e)
    {
        formData.Agree = e.Value;
        UpdateSubmitButton();
    }

    private void UpdateSubmitButton()
    {
        bool isAgreed = AgreeSwitch.IsToggled;
        
        SubmitButton.IsEnabled = isAgreed;
        SubmitButton.BackgroundColor = isAgreed ? Color.FromArgb("#007BFF") : Colors.LightGray;
        SubmitButton.TextColor = isAgreed ? Colors.White : Colors.Gray;
    }

    private void OnSubmitClicked(object sender, EventArgs e)
    {
        formData.LastName = LastNameInput.Value;
        formData.FirstName = FirstNameInput.Value;
        formData.MiddleName = MiddleNameInput.Value;
        formData.Age = AgeInput.Value;
        formData.Phone = PhoneInput.Value;
        formData.Gender = MaleRadio.IsChecked ? "Мужской" : "Женский";

        DisplayAlert("Данные анкеты",
            $"Фамилия: {formData.LastName}\n" +
            $"Имя: {formData.FirstName}\n" +
            $"Отчество: {formData.MiddleName}\n" +
            $"Возраст: {formData.Age} лет\n" +
            $"Телефон: {formData.Phone}\n" +
            $"Пол: {formData.Gender}",
            "OK");
    }

    private void OnMaleTapped(object sender, TappedEventArgs e)
    {
        MaleRadio.IsChecked = true;
        FemaleRadio.IsChecked = false;
    }

    private void OnFemaleTapped(object sender, TappedEventArgs e)
    {
        FemaleRadio.IsChecked = true;
        MaleRadio.IsChecked = false;
    }
}