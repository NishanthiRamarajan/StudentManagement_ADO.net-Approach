(function () {
  'use strict';

  function data(r) { return r.data; }

  // Shared CRUD calls so each resource service stays tiny.
  function crudService($http, base) {
    return {
      getAll:  function ()          { return $http.get(base).then(data); },
      getById: function (id)        { return $http.get(base + '/' + id).then(data); },
      create:  function (model)     { return $http.post(base, model).then(data); },
      update:  function (id, model) { return $http.put(base + '/' + id, model).then(data); },
      remove:  function (id)        { return $http.delete(base + '/' + id).then(data); }
    };
  }

  angular.module('smApp')
    .factory('StudentService', ['$http', 'API_BASE', function ($http, API_BASE) {
      return crudService($http, API_BASE + '/student');
    }])
    .factory('TeacherService', ['$http', 'API_BASE', function ($http, API_BASE) {
      return crudService($http, API_BASE + '/teacher');
    }])
    .factory('SubjectService', ['$http', 'API_BASE', function ($http, API_BASE) {
      return crudService($http, API_BASE + '/subjects');
    }])
    .factory('ExamService', ['$http', 'API_BASE', function ($http, API_BASE) {
      return crudService($http, API_BASE + '/examinations');
    }])

    .factory('MarksService', ['$http', 'API_BASE', function ($http, API_BASE) {
      var base = API_BASE + '/marks';
      return {
        getAll:    function ()      { return $http.get(base).then(data); },
        byStudent: function (id)    { return $http.get(base + '/student/' + id).then(data); },
        create:    function (model) { return $http.post(base, model).then(data); }
      };
    }])

    .factory('AttendanceService', ['$http', 'API_BASE', function ($http, API_BASE) {
      var base = API_BASE + '/attendance';
      return {
        getAll:    function ()      { return $http.get(base).then(data); },
        byStudent: function (id)    { return $http.get(base + '/student/' + id).then(data); },
        create:    function (model) { return $http.post(base, model).then(data); }
      };
    }])

    .factory('TimetableService', ['$http', 'API_BASE', function ($http, API_BASE) {
      var base = API_BASE + '/timetable';
      return {
        getAll:    function ()   { return $http.get(base).then(data); },
        byStudent: function (id) { return $http.get(base + '/student/' + id).then(data); }
      };
    }])

    // Profile, overview and search (server-side search, parameterized LIKE)
    .factory('PortalService', ['$http', 'API_BASE', function ($http, API_BASE) {
      return {
        me:       function ()   { return $http.get(API_BASE + '/profile/me').then(data); },
        student:  function (id) { return $http.get(API_BASE + '/profile/student/' + id).then(data); },
        teacher:  function (id) { return $http.get(API_BASE + '/profile/teacher/' + id).then(data); },
        overview: function ()   { return $http.get(API_BASE + '/overview').then(data); },
        search:   function (q)  { return $http.get(API_BASE + '/search', { params: { q: q } }).then(data); }
      };
    }]);
})();
