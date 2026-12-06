(function () {
  'use strict';

  angular.module('smApp').factory('AuthInterceptor',
    ['$q', '$location', '$rootScope', '$window', function ($q, $location, $rootScope, $window) {
      return {
        request: function (config) {
          var token = $window.sessionStorage.getItem('sm_token');
          if (token) {
            config.headers = config.headers || {};
            config.headers.Authorization = 'Bearer ' + token;
          }
          return config;
        },

        responseError: function (rejection) {
          if (rejection.status === 401 && $location.path() !== '/login') {
            // Only treat 401 as "session expired" when we had a token
            if ($window.sessionStorage.getItem('sm_token')) {
              $window.sessionStorage.removeItem('sm_token');
              $rootScope.authError = 'Your session has expired. Please log in again.';
            }
            $location.path('/login');
          } else if (rejection.status === 403) {
            $rootScope.authError = 'You do not have permission to perform this action.';
          }
          return $q.reject(rejection);
        }
      };
    }]);
})();
