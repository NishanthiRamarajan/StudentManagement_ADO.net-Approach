(function () {
  'use strict';

  // The JWT lives in sessionStorage: it is cleared when the tab is closed and is not shared between tabs.
  var TOKEN_KEY = 'sm_token';
  var ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
  var NAME_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/name';

  angular.module('smApp').factory('AuthService', ['$http', '$window', 'API_BASE', function ($http, $window, API_BASE) {

    function getToken() {
      return $window.sessionStorage.getItem(TOKEN_KEY);
    }

    function decode(token) {
      try {
        var payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
        return JSON.parse($window.atob(payload));
      } catch (e) {
        return null;
      }
    }

    function claims() {
      var token = getToken();
      return token ? decode(token) : null;
    }

    function isExpired(c) {
      return !c || (c.exp && c.exp * 1000 < Date.now());
    }

    var service = {
      login: function (credentials) {
        return $http.post(API_BASE + '/auth/login', credentials).then(function (response) {
          $window.sessionStorage.setItem(TOKEN_KEY, response.data.token);
          return response.data;
        });
      },

      register: function (model) {
        return $http.post(API_BASE + '/auth/register', model).then(function (r) { return r.data; });
      },

      // Forgot password: ask for a reset link, then set a new password with the token from the link
      forgotPassword: function (email) {
        return $http.post(API_BASE + '/auth/forgot-password', { email: email }).then(function (r) { return r.data; });
      },

      resetPassword: function (model) {
        return $http.post(API_BASE + '/auth/reset-password', model).then(function (r) { return r.data; });
      },

      changePassword: function (model) {
        return $http.post(API_BASE + '/auth/change-password', model).then(function (r) { return r.data; });
      },

      logout: function () {
        $window.sessionStorage.removeItem(TOKEN_KEY);
      },

      getToken: getToken,

      isLoggedIn: function () {
        var c = claims();
        return !!c && !isExpired(c);
      },

      user: function () {
        var c = claims();
        return c ? { name: c[NAME_CLAIM] || c.name || '', role: c[ROLE_CLAIM] || c.role || '' } : null;
      },

      role: function () {
        var u = service.user();
        return u ? u.role : null;
      },

      isStudent: function () { return service.role() === 'Student'; },
      isTeacher: function () { return service.role() === 'Teacher'; },
      isAdmin: function () { return service.role() === 'Admin'; },

      // Teacher and Admin can create / update / delete students, subjects, exams, marks, attendance.
      // Student is read-only.
      canModify: function () {
        var r = service.role();
        return r === 'Teacher' || r === 'Admin';
      },

      // Teacher accounts can only be managed by an Admin (a Teacher cannot edit Teachers).
      canManageTeachers: function () {
        return service.role() === 'Admin';
      }
    };

    return service;
  }]);
})();
