(function () {
  'use strict';

  angular.module('smApp').controller('TeacherController',
    ['TeacherService', 'AuthService', 'CrudFactory', function (TeacherService, AuthService, CrudFactory) {
      var vm = this;

      CrudFactory.attach(vm, {
        service: TeacherService,
        singular: 'teacher',
        plural: 'teachers',
        idField: 'teacherId',
        listKey: 'teachers',
        csvName: 'teachers.csv',
        fields: ['name', 'email', 'employeeNumber', 'department'],
        columns: [
          { key: 'teacherId', label: 'ID' }, { key: 'name', label: 'Name' }, { key: 'email', label: 'Email' },
          { key: 'employeeNumber', label: 'Employee number' }, { key: 'department', label: 'Department' }
        ],
        // A Teacher can read teachers but cannot add, edit or delete them: Admin only
        canModify: AuthService.canManageTeachers,
        blank: function () {
          return { name: '', dob: null, email: '', password: '', employeeNumber: '', department: '' };
        },
        toForm: function (t) {
          return { name: t.name, dob: null, email: t.email, employeeNumber: t.employeeNumber, department: t.department };
        }
      });

      vm.load();
    }]);
})();
