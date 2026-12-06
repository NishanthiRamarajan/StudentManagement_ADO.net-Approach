(function () {
  'use strict';

  angular.module('smApp').controller('SubjectController',
    ['SubjectService', 'AuthService', 'CrudFactory', '$location', function (SubjectService, AuthService, CrudFactory, $location) {
      var vm = this;

      CrudFactory.attach(vm, {
        service: SubjectService,
        singular: 'subject',
        plural: 'subjects',
        idField: 'subjectId',
        listKey: 'subjects',
        csvName: 'subjects.csv',
        initialQuery: $location.search().q || '',     // search results link here
        fields: ['subjectCode', 'subjectName', 'department', 'semester'],
        columns: [
          { key: 'subjectId', label: 'ID' }, { key: 'subjectCode', label: 'Code' }, { key: 'subjectName', label: 'Name' },
          { key: 'department', label: 'Department' }, { key: 'semester', label: 'Semester' }
        ],
        canModify: AuthService.canModify,
        blank: function () {
          return { subjectCode: '', subjectName: '', department: '', semester: 1 };
        },
        toForm: function (s) {
          return { subjectCode: s.subjectCode, subjectName: s.subjectName, department: s.department, semester: s.semester };
        }
      });

      vm.load();
    }]);
})();
