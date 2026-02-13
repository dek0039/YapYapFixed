using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using YapYap.Models;

namespace YapYap.Views
{
    public class MessageTemplateSelector : DataTemplateSelector
    {
        public DataTemplate MyMessageTemplate { get; set; }
        public DataTemplate OtherMessageTemplate { get; set; }

        protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
        {
            if (item is ChatMessage message)
            {
                return message.IsFromCurrentUser ? MyMessageTemplate : OtherMessageTemplate;
            }

            return base.SelectTemplateCore(item, container);
        }
    }
}