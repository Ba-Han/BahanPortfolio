using BahanPortfolio.MAUI.Models;
using BahanPortfolio.MAUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Javax.Security.Auth;
using System.Text.RegularExpressions;
using static Java.Util.Jar.Attributes;

namespace BahanPortfolio.MAUI.ViewModels;

public partial class ContactViewModel : ObservableObject
{
	private readonly PortfolioApiService _apiService;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(FooterText))]
	private Settings? _siteSetting;

	[ObservableProperty] private string _name = string.Empty;
	[ObservableProperty] private string _email = string.Empty;
	[ObservableProperty] private string _phone = string.Empty;
	[ObservableProperty] private string _subject = string.Empty;
	[ObservableProperty] private string _message = string.Empty;

	[ObservableProperty] private string _nameError = string.Empty;
	[ObservableProperty] private string _emailError = string.Empty;
	[ObservableProperty] private string _subjectError = string.Empty;
	[ObservableProperty] private string _messageError = string.Empty;

	[ObservableProperty] private bool _isSubmitting;
	[ObservableProperty] private bool _submitted;
	[ObservableProperty] private string _errorMessage = string.Empty;

	public bool ShowForm => !Submitted;

	public ContactViewModel(PortfolioApiService apiService)
	{
		_apiService = apiService;
	}

	public string FooterText
	{
		get
		{
			var name = !string.IsNullOrWhiteSpace(SiteSetting?.FullName)
				? SiteSetting.FullName.Trim()
				: "Ba Han";

			return !string.IsNullOrWhiteSpace(SiteSetting?.FooterCopyrightText)
				? $"© {SiteSetting.FooterCopyrightText.Trim()} {name}. All Rights Reserved."
				: $"© {DateTime.Now.Year} {name}. All Rights Reserved.";
		}
	}

	partial void OnSubmittedChanged(bool value)
	{
		OnPropertyChanged(nameof(ShowForm));
	}

	[RelayCommand]
	private async Task SubmitAsync()
	{
		if (IsSubmitting || !Validate())
			return;

		try
		{
			IsSubmitting = true;
			ErrorMessage = string.Empty;

			var request = new ContactRequest
			{
				Name = Name.Trim(),
				Email = Email.Trim(),
				Phone = Phone.Trim(),
				Subject = Subject.Trim(),
				Message = Message.Trim()
			};

			await _apiService.SendContactMessageAsync(request);

			// Reset form and show success state
			Name = string.Empty;
			Email = string.Empty;
			Phone = string.Empty;
			Subject = string.Empty;
			Message = string.Empty;
			Submitted = true;
		}
		catch (Exception ex)
		{
			ErrorMessage = $"Unable to send message: {ex.Message}";
		}
		finally
		{
			IsSubmitting = false;
		}
	}

	private bool Validate()
	{
		NameError = string.IsNullOrWhiteSpace(Name) ? "Name is required." : string.Empty;

		if (string.IsNullOrWhiteSpace(Email))
			EmailError = "Email is required.";
		else if (!Regex.IsMatch(Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
			EmailError = "Please enter a valid email address.";
		else
			EmailError = string.Empty;

		SubjectError = string.IsNullOrWhiteSpace(Subject) ? "Subject is required." : string.Empty;
		MessageError = string.IsNullOrWhiteSpace(Message) ? "Message is required." : string.Empty;

		return string.IsNullOrEmpty(NameError)
			&& string.IsNullOrEmpty(EmailError)
			&& string.IsNullOrEmpty(SubjectError)
			&& string.IsNullOrEmpty(MessageError);
	}

	[RelayCommand]
	private void SendAnother()
	{
		Submitted = false;
		ErrorMessage = string.Empty;
	}

	[RelayCommand]
	private async Task OpenUrlAsync(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
			return;

		if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
		{
			await Launcher.Default.OpenAsync(uri);
		}
	}

	[RelayCommand]
	private async Task GoToProjectsAsync()
	{
		await Shell.Current.GoToAsync("//projects");
	}
}