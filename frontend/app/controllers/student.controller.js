(function () {
  'use strict';

  angular.module('smApp').controller('StudentController',
    ['StudentService', 'AuthService', 'CrudFactory', function (StudentService, AuthService, CrudFactory) {
      var vm = this;

      CrudFactory.attach(vm, {
        service: StudentService,
        singular: 'student',
        plural: 'students',
        idField: 'studentId',
        listKey: 'students',
        csvName: 'students.csv',
        fields: ['name', 'email', 'registerNumber', 'department', 'year'],
        columns: [
          { key: 'studentId', label: 'ID' }, { key: 'name', label: 'Name' }, { key: 'email', label: 'Email' },
          { key: 'registerNumber', label: 'Register number' }, { key: 'department', label: 'Department' }, { key: 'year', label: 'Year' }
        ],
        canModify: AuthService.canModify,
        blank: function () {
          return { name: '', dob: null, email: '', password: '', registerNumber: '', department: '', year: 1 };
        },
        // The API does not return DOB, so it has to be entered again on update
        toForm: function (s) {
          return { name: s.name, dob: null, email: s.email, registerNumber: s.registerNumber, department: s.department, year: s.year };
        }
      });

      vm.load();
    }]);
})();
