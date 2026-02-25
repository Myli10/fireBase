using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using fireBase.Service;
using KasatotFireBase.Service.Firebase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fireBase.ViewModals
{
    public partial class SIgnInViewModal: ObservableObject
    {
        private FirebaseAuthService _authService;
        [ObservableProperty]
        private bool _isBusy;
        [ObservableProperty]
        private string _errorMessage;
        [ObservableProperty]
        private string _userEmail;
        [ObservableProperty]
        private string _userPassword;
        public SIgnInViewModal()
        {
            _authService = new FirebaseAuthService(new LogService());
            //debug mode
            UserEmail = "levmyli@gmail.com";
            UserPassword = "123456";
        }

        [RelayCommand]
        private async void SignIn()
        {
            string ErrorMessag = string.Empty;
            try
            {
                IsBusy = true;
                string userId = await _authService.SignIn(UserEmail, UserPassword);
                IsBusy = false;
                Application.Current!.Windows[0].Page = new AppShell();
                
            }
            catch (Exception ex)
            {
                IsBusy = false;
                ErrorMessage = ex.Message;
                //await Shell.Current.DisplayAlert("SingIn", ex.Message, "cancel" );
                
            }
        }
    }
}
