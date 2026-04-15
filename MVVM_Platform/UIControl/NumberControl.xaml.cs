using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UIControl;

namespace UIControl
{
    /// <summary>
    /// NumberControl.xaml 的交互逻辑
    /// </summary>
    public partial class NumberControl :UserControl, INotifyPropertyChanged
    {

        #region 依赖附加属性
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Value.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(NumberControl), new PropertyMetadata(0.0 ,OnValueChanged));

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (NumberControl)d;
            double newValue = (double)e.NewValue;
            double oldValue = (double)e.OldValue;
            //判断值是否在范围内
            if (control.MaxValue< newValue && newValue>control.MinValue)
            {
                control.SetValue(ValueProperty, newValue);
                control.NotifyPropertyChanged(nameof(Value));
            }
            else
            {
                control.SetValue(ValueProperty, oldValue);
                control.NotifyPropertyChanged(nameof(Value));
            }
        }

        /// <summary>
        /// 递增值
        /// </summary>
        public double ZIncrement
        {
            get { return (double)GetValue(ZIncrementProperty); }
            set { SetValue(ZIncrementProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ZIncrement.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ZIncrementProperty =
            DependencyProperty.Register("ZIncrement", typeof(double), typeof(NumberControl), new FrameworkPropertyMetadata(0.0,FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,OnZIncrement));

        private static void OnZIncrement(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (NumberControl)d;
            double newValue = (double)e.NewValue;
            double oldValue = (double)e.OldValue;
            //判断值是否在范围内
            if (control.MaxValue <= newValue && newValue >= control.MinValue)
            {
                control.SetValue(ZIncrementProperty, newValue);
                control.NotifyPropertyChanged(nameof(Value));
            }
            else
            {
                control.SetValue(ZIncrementProperty, oldValue);
            }
        }

        #endregion
        //public event RoutedEventHandler ValueChange
        //{
        //    add => AddHandler(valueChange, value);
        //    remove => RemoveHandler(valueChange, value);
        //}

        //// Using a DependencyProperty as the backing store for ValueChange.  This enables animation, styling, binding, etc...
        //public static readonly RoutedEvent valueChange =
        //    EventManager.RegisterRoutedEvent("ValueChange", RoutingStrategy.Bubble, typeof(RoutedEventHandler),
        //        typeof(NumberControl));

        public NumberControl()
        {
            InitializeComponent();
            valueText.SetBinding(TextBox.TextProperty, 
                new Binding("Value") { Source = this, Converter = new DoubleValueConverter() });
        }

       
        public double MaxValue { get; set; }
        public double MinValue { get; set; }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        public void NotifyPropertyChanged(string propertyName)
        {
             PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion


        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                Value = double.Parse(valueText.Text);
            }
            catch (Exception)
            {

                Value = 0;
            }
            upButton.IsEnabled = Value < MaxValue;
            downButton.IsEnabled = Value > MinValue;
        }

        private void downButton_Click(object sender, RoutedEventArgs e)
        {
            var newValue = (Value + ZIncrement);
            Value = newValue < MinValue ? newValue : Value;

            upButton.IsEnabled = Value < MaxValue;
            downButton.IsEnabled = Value > MinValue;
        }

        private void upButton_Click(object sender, RoutedEventArgs e)
        {
            var newValue = (Value + ZIncrement);
            Value = newValue > MaxValue ? newValue : Value;

            upButton.IsEnabled = Value < MaxValue;
            downButton.IsEnabled = Value > MinValue;
        }
    }

    [ValueConversion(typeof(double),typeof(string))]
    public class DoubleValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                return value.ToString();
            }
            catch (Exception)
            {

                return "0";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                return double.Parse((string)value);
            }
            catch (Exception)
            {

                return 0;
            }
        }
    }
}
