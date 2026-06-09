using Microsoft.Xaml.Interactivity;
using System.Windows.Input;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Yugen.Mosaic.Uwp.Behaviors
{
	public sealed class ItemClickBehavior : Behavior<ListViewBase>
	{
		#region DependencyProperties

		public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
			nameof(Command),
			typeof(ICommand),
			typeof(ItemClickBehavior),
			new PropertyMetadata(default(ICommand)));

		public ICommand Command
		{
			get => (ICommand)GetValue(CommandProperty);
			set => SetValue(CommandProperty, value);
		}

		#endregion DependencyProperties

		protected override void OnAttached()
		{
			base.OnAttached();

			if (AssociatedObject != null)
			{
				AssociatedObject.ItemClick += HandleItemClick;
			}
		}

		protected override void OnDetaching()
		{
			base.OnDetaching();

			if (AssociatedObject != null)
			{
				AssociatedObject.ItemClick -= HandleItemClick;
			}
		}

		private void HandleItemClick(object sender, ItemClickEventArgs e)
		{
			if (Command is ICommand command &&
				command.CanExecute(e.ClickedItem))
			{
				command.Execute(e.ClickedItem);
			}
		}
	}
}