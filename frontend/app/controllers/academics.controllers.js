(function () {
  'use strict';

  function byId(list, key) {
    var map = {};
    (list || []).forEach(function (item) { map[item[key]] = item; });
    return map;
  }

  angular.module('smApp')

    // ------------------------------------------------------------ Examinations
    .controller('ExamController', ['$q', 'ExamService', 'SubjectService', 'AuthService', 'CrudFactory',
      function ($q, ExamService, SubjectService, AuthService, CrudFactory) {
        var vm = this;
        vm.lookup = { subjects: [] };

        CrudFactory.attach(vm, {
          service: ExamService,
          singular: 'examination',
          plural: 'examinations',
          idField: 'examinationId',
          listKey: 'exams',
          csvName: 'examinations.csv',
          sortField: 'examDate',
          fields: ['examName', 'subjectName', 'subjectCode', 'totalMarks'],
          columns: [
            { key: 'examinationId', label: 'ID' }, { key: 'examName', label: 'Exam' }, { key: 'subjectCode', label: 'Subject code' },
            { key: 'subjectName', label: 'Subject' }, { key: 'examDate', label: 'Date' }, { key: 'totalMarks', label: 'Total marks' }
          ],
          canModify: AuthService.canModify,
          fetch: function () {
            return $q.all([ExamService.getAll(), SubjectService.getAll()]).then(function (r) {
              var subjects = byId(r[1], 'subjectId');
              vm.lookup.subjects = r[1];
              return r[0].map(function (e) {
                var s = subjects[e.subjectId] || {};
                return angular.extend({}, e, { subjectName: s.subjectName || '', subjectCode: s.subjectCode || '' });
              });
            });
          },
          blank: function () { return { subjectId: null, examName: '', examDate: null, totalMarks: 100 }; }
        });

        vm.load();
      }])

    // ------------------------------------------------------------ Marks
    .controller('MarksController', ['$q', 'MarksService', 'StudentService', 'ExamService', 'SubjectService',
      'PortalService', 'AuthService', 'CrudFactory',
      function ($q, MarksService, StudentService, ExamService, SubjectService, PortalService, AuthService, CrudFactory) {
        var vm = this;
        vm.lookup = { students: [], exams: [] };
        vm.isStudent = AuthService.isStudent;

        function decorate(marks, students, exams, subjects) {
          var s = byId(students, 'studentId'), e = byId(exams, 'examinationId'), sub = byId(subjects, 'subjectId');
          return marks.map(function (m) {
            var exam = e[m.examinationId] || {};
            return angular.extend({}, m, {
              studentName: (s[m.studentId] || {}).name || ('Student #' + m.studentId),
              registerNumber: (s[m.studentId] || {}).registerNumber || '',
              examName: exam.examName || ('Exam #' + m.examinationId),
              subjectName: (sub[exam.subjectId] || {}).subjectName || ''
            });
          });
        }

        CrudFactory.attach(vm, {
          service: MarksService,
          singular: 'marks entry',
          plural: 'marks',
          idField: 'markId',
          listKey: 'marks',
          csvName: 'marks.csv',
          fields: ['studentName', 'registerNumber', 'examName', 'subjectName', 'grade'],
          columns: [
            { key: 'studentName', label: 'Student' }, { key: 'registerNumber', label: 'Register number' }, { key: 'examName', label: 'Exam' },
            { key: 'subjectName', label: 'Subject' }, { key: 'marksObtained', label: 'Marks' }, { key: 'totalMarks', label: 'Total' },
            { key: 'percentage', label: 'Percentage' }, { key: 'grade', label: 'Grade' }
          ],
          canModify: AuthService.canModify,
          fetch: function () {
            // A Student only ever receives their own marks; Teacher/Admin receive everyone's
            if (AuthService.isStudent()) {
              return PortalService.me().then(function (me) {
                return $q.all([MarksService.byStudent(me.profile.studentId), ExamService.getAll(), SubjectService.getAll()])
                  .then(function (r) { return decorate(r[0], [{ studentId: me.profile.studentId, name: me.profile.name, registerNumber: me.profile.registerNumber }], r[1], r[2]); });
              });
            }
            return $q.all([MarksService.getAll(), StudentService.getAll(), ExamService.getAll(), SubjectService.getAll()])
              .then(function (r) {
                vm.lookup.students = r[1];
                vm.lookup.exams = r[2].map(function (x) {
                  var sub = byId(r[3], 'subjectId')[x.subjectId] || {};
                  return angular.extend({}, x, { label: x.examName + ' - ' + (sub.subjectName || '') });
                });
                return decorate(r[0], r[1], r[2], r[3]);
              });
          },
          blank: function () { return { studentId: null, examinationId: null, marksObtained: null }; }
        });

        vm.load();
      }])

    // ------------------------------------------------------------ Attendance
    .controller('AttendanceController', ['$q', 'AttendanceService', 'StudentService', 'SubjectService',
      'PortalService', 'AuthService', 'CrudFactory',
      function ($q, AttendanceService, StudentService, SubjectService, PortalService, AuthService, CrudFactory) {
        var vm = this;
        vm.lookup = { students: [], subjects: [] };
        vm.statuses = ['Present', 'Absent', 'Late'];
        vm.isStudent = AuthService.isStudent;

        vm.statusClass = function (status) {
          return status === 'Present' ? 'good' : (status === 'Late' ? 'mid' : 'bad');
        };

        function decorate(records, students, subjects) {
          var s = byId(students, 'studentId'), sub = byId(subjects, 'subjectId');
          return records.map(function (a) {
            return angular.extend({}, a, {
              studentName: (s[a.studentId] || {}).name || ('Student #' + a.studentId),
              registerNumber: (s[a.studentId] || {}).registerNumber || '',
              subjectName: (sub[a.subjectId] || {}).subjectName || ('Subject #' + a.subjectId)
            });
          });
        }

        CrudFactory.attach(vm, {
          service: AttendanceService,
          singular: 'attendance record',
          plural: 'attendance',
          idField: 'attendanceId',
          listKey: 'records',
          csvName: 'attendance.csv',
          sortField: 'attendanceDate',
          fields: ['studentName', 'registerNumber', 'subjectName', 'status'],
          columns: [
            { key: 'studentName', label: 'Student' }, { key: 'registerNumber', label: 'Register number' },
            { key: 'subjectName', label: 'Subject' }, { key: 'attendanceDate', label: 'Date' }, { key: 'status', label: 'Status' }
          ],
          canModify: AuthService.canModify,
          fetch: function () {
            if (AuthService.isStudent()) {
              return PortalService.me().then(function (me) {
                return $q.all([AttendanceService.byStudent(me.profile.studentId), SubjectService.getAll()])
                  .then(function (r) { return decorate(r[0], [{ studentId: me.profile.studentId, name: me.profile.name, registerNumber: me.profile.registerNumber }], r[1]); });
              });
            }
            return $q.all([AttendanceService.getAll(), StudentService.getAll(), SubjectService.getAll()]).then(function (r) {
              vm.lookup.students = r[1];
              vm.lookup.subjects = r[2];
              return decorate(r[0], r[1], r[2]);
            });
          },
          blank: function () { return { studentId: null, subjectId: null, attendanceDate: null, status: 'Present' }; }
        });

        vm.load();
      }])

    // ------------------------------------------------------------ Timetable (read-only)
    .controller('TimetableController', ['$q', 'TimetableService', 'StudentService', 'TeacherService', 'SubjectService',
      'PortalService', 'AuthService', 'CrudFactory',
      function ($q, TimetableService, StudentService, TeacherService, SubjectService, PortalService, AuthService, CrudFactory) {
        var vm = this;
        vm.isStudent = AuthService.isStudent;
        vm.time = function (t) { return t ? String(t).slice(0, 5) : ''; };

        function decorate(rows, students, teachers, subjects) {
          var s = byId(students, 'studentId'), t = byId(teachers, 'teacherId'), sub = byId(subjects, 'subjectId');
          return rows.map(function (r) {
            return angular.extend({}, r, {
              studentName: (s[r.studentId] || {}).name || '',
              teacherName: (t[r.teacherId] || {}).name || '',
              subjectName: (sub[r.subjectId] || {}).subjectName || ('Subject #' + r.subjectId)
            });
          });
        }

        CrudFactory.attach(vm, {
          service: TimetableService,
          singular: 'timetable entry',
          plural: 'timetable',
          idField: 'timetableId',
          listKey: 'slots',
          csvName: 'timetable.csv',
          fields: ['studentName', 'teacherName', 'subjectName', 'dayOfWeek'],
          columns: [
            { key: 'dayOfWeek', label: 'Day' }, { key: 'startTime', label: 'Start' }, { key: 'endTime', label: 'End' },
            { key: 'subjectName', label: 'Subject' }, { key: 'teacherName', label: 'Teacher' }, { key: 'studentName', label: 'Student' }
          ],
          canModify: function () { return false; },     // view only
          fetch: function () {
            if (AuthService.isStudent()) {
              return PortalService.me().then(function (me) {
                return $q.all([TimetableService.byStudent(me.profile.studentId), TeacherService.getAll(), SubjectService.getAll()])
                  .then(function (r) { return decorate(r[0], [{ studentId: me.profile.studentId, name: me.profile.name }], r[1], r[2]); });
              });
            }
            return $q.all([TimetableService.getAll(), StudentService.getAll(), TeacherService.getAll(), SubjectService.getAll()])
              .then(function (r) { return decorate(r[0], r[1], r[2], r[3]); });
          },
          blank: function () { return {}; }
        });

        vm.load();
      }]);
})();
