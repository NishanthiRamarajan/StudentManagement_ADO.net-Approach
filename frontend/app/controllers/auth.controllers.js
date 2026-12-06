(function () {
  'use strict';

  function messageFrom(error, fallback) {
    if (error && error.data) {
      if (error.data.message) { return error.data.message; }
      if (typeof error.data === 'string' && error.data) { return error.data; }
      if (error.data.errors) {
        var first = Object.keys(error.data.errors)[0];
        return error.data.errors[first][0];
      }
    }
    return fallback;
  }

  angular.module('smApp')
    .constant('messageFrom', messageFrom)

    .controller('NavController', ['$location', 'AuthService', function ($location, AuthService) {
      var vm = this;
      vm.term = '';
      vm.isLoggedIn = AuthService.isLoggedIn;
      vm.user = AuthService.user;
      vm.role = AuthService.role;

      vm.logout = function () {
        AuthService.logout();
        $location.path('/login');
      };

      // Header search box -> /search?q=...
      vm.search = function () {
        var term = (vm.term || '').trim();
        if (!term) { return; }
        $location.path('/search').search({ q: term });
      };
    }])

    .controller('LoginController', ['$location', 'AuthService', 'messageFrom', function ($location, AuthService, messageFrom) {
      var vm = this;
      vm.credentials = { email: '', password: '' };
      vm.error = null;
      vm.loading = false;

      vm.login = function () {
        vm.error = null;
        vm.loading = true;
        AuthService.login(vm.credentials).then(function (data) {
          // First login with a temporary password -> force a password change
          $location.path(data.mustChangePassword ? '/change-password' : '/home');
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Login failed. Please try again.');
        }).finally(function () {
          vm.loading = false;
        });
      };
    }])

    .controller('RegisterController', ['$location', 'AuthService', 'messageFrom', function ($location, AuthService, messageFrom) {
      var vm = this;
      vm.designations = ['Student', 'Teacher'];
      vm.model = { name: '', dob: null, designation: 'Student', email: '', password: '' };
      vm.error = null;
      vm.success = null;
      vm.loading = false;

      vm.register = function () {
        vm.error = null;
        vm.success = null;
        vm.loading = true;
        AuthService.register(vm.model).then(function () {
          vm.success = 'Registration successful. You can log in now.';
          $location.path('/login');
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Registration failed.');
        }).finally(function () {
          vm.loading = false;
        });
      };
    }])

    .controller('ForgotPasswordController', ['AuthService', 'messageFrom', function (AuthService, messageFrom) {
      var vm = this;
      vm.email = '';
      vm.message = null;
      vm.developmentLink = null;   // only sent by the API in Development when no SMTP server is configured
      vm.error = null;
      vm.loading = false;

      vm.submit = function () {
        vm.error = null;
        vm.message = null;
        vm.developmentLink = null;
        vm.loading = true;

        return AuthService.forgotPassword(vm.email).then(function (data) {
          vm.message = data.message;
          vm.developmentLink = data.developmentLink || null;
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Could not send the reset link. Please try again.');
        }).finally(function () {
          vm.loading = false;
        });
      };
    }])

    .controller('ResetPasswordController', ['$location', 'AuthService', 'messageFrom', function ($location, AuthService, messageFrom) {
      var vm = this;
      vm.token = $location.search().token || '';
      vm.model = { newPassword: '', confirmNewPassword: '' };
      vm.error = vm.token ? null : 'This reset link is incomplete. Please request a new one.';
      vm.success = null;
      vm.loading = false;

      vm.submit = function () {
        if (!vm.token) { return; }

        vm.error = null;
        vm.success = null;
        vm.loading = true;

        return AuthService.resetPassword({
          token: vm.token,
          newPassword: vm.model.newPassword,
          confirmNewPassword: vm.model.confirmNewPassword
        }).then(function (data) {
          vm.success = data.message || 'Password reset successfully.';
          vm.model = { newPassword: '', confirmNewPassword: '' };
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Could not reset the password.');
        }).finally(function () {
          vm.loading = false;
        });
      };
    }])

    .controller('ChangePasswordController', ['$location', 'AuthService', 'messageFrom', function ($location, AuthService, messageFrom) {
      var vm = this;
      vm.model = { currentPassword: '', newPassword: '', confirmNewPassword: '' };
      vm.error = null;
      vm.success = null;

      vm.submit = function () {
        vm.error = null;
        vm.success = null;
        AuthService.changePassword(vm.model).then(function (data) {
          vm.success = data.message || 'Password changed.';
          AuthService.logout();           // the old token still says MustChangePassword
          $location.path('/login');
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Could not change the password.');
        });
      };
    }]);
})();
