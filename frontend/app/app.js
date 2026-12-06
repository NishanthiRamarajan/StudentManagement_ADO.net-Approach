(function () {
  'use strict';

  angular
    .module('smApp', ['ngRoute'])
    // API address comes from config.js (generated for GitHub Pages) with a local default
    .constant('API_BASE', (window.APP_CONFIG && window.APP_CONFIG.API_BASE) || 'http://localhost:5018/api')
    .config(['$routeProvider', '$httpProvider', function ($routeProvider, $httpProvider) {
      var page = function (name, ctrl, access, extra) {
        return angular.extend({
          templateUrl: 'views/' + name + '.html',
          controller: ctrl,
          controllerAs: 'vm',
          access: access
        }, extra || {});
      };

      $routeProvider
        .when('/home',            page('home', 'HomeController', 'public'))
        .when('/login',           page('login', 'LoginController', 'public'))
        .when('/register',        page('register', 'RegisterController', 'public'))
        .when('/forgot-password', page('forgot-password', 'ForgotPasswordController', 'public'))
        .when('/reset-password',  page('reset-password', 'ResetPasswordController', 'public'))
        .when('/change-password', page('change-password', 'ChangePasswordController', 'auth'))
        .when('/profile',         page('profile', 'ProfileController', 'auth', { mode: 'me' }))
        .when('/students',        page('students', 'StudentController', 'auth'))
        .when('/students/:id',    page('profile', 'ProfileController', 'auth', { mode: 'student' }))
        .when('/teachers',        page('teachers', 'TeacherController', 'auth'))
        .when('/teachers/:id',    page('profile', 'ProfileController', 'auth', { mode: 'teacher' }))
        .when('/subjects',        page('subjects', 'SubjectController', 'auth'))
        .when('/exams',           page('exams', 'ExamController', 'auth'))
        .when('/marks',           page('marks', 'MarksController', 'auth'))
        .when('/attendance',      page('attendance', 'AttendanceController', 'auth'))
        .when('/timetable',       page('timetable', 'TimetableController', 'auth'))
        .when('/search',          page('search', 'SearchController', 'auth'))
        .otherwise({ redirectTo: '/home' });

      // The JWT is attached to every request by this interceptor
      $httpProvider.interceptors.push('AuthInterceptor');
    }])
    .run(['$rootScope', '$location', 'AuthService', function ($rootScope, $location, AuthService) {
      // Route guard: protected pages need a valid token
      $rootScope.$on('$routeChangeStart', function (event, next) {
        $rootScope.authError = null;
        var access = next && next.access;

        if (access === 'auth' && !AuthService.isLoggedIn()) {
          event.preventDefault();
          $location.path('/login');
        }
      });
    }]);
})();
