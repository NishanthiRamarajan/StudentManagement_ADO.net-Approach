(function () {
  'use strict';

  var DAYS = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];

  angular.module('smApp').controller('ProfileController', [
    '$q', '$route', '$routeParams', '$window', 'AuthService', 'PortalService', 'MarksService',
    'AttendanceService', 'TimetableService', 'ExamService', 'SubjectService', 'TeacherService', 'messageFrom',
    function ($q, $route, $routeParams, $window, AuthService, PortalService, MarksService,
              AttendanceService, TimetableService, ExamService, SubjectService, TeacherService, messageFrom) {
      var vm = this;

      // 'me' = own profile, 'student' / 'teacher' = opened from a list or search result
      var mode = ($route.current && $route.current.mode) || 'me';

      vm.mode = mode;
      vm.isOwn = mode === 'me';
      vm.loading = false;
      vm.error = null;
      vm.warning = null;

      vm.full = null;
      vm.p = null;               // core profile
      vm.subjects = [];
      vm.related = [];           // mentors (student) / mentees (teacher)

      vm.marks = [];
      vm.average = null;
      vm.attendanceRecords = [];
      vm.attendance = { total: 0, present: 0, absent: 0, late: 0, percent: 0 };
      vm.timetableDays = [];

      vm.canModify = AuthService.canModify;

      // ---------- small view helpers ----------
      vm.initials = function (name) {
        return (name || '?').split(/\s+/).filter(Boolean).slice(0, 2).map(function (w) { return w[0].toUpperCase(); }).join('');
      };

      vm.age = function (dob) {
        if (!dob) { return ''; }
        var birth = new Date(dob), now = new Date();
        var years = now.getFullYear() - birth.getFullYear();
        var m = now.getMonth() - birth.getMonth();
        if (m < 0 || (m === 0 && now.getDate() < birth.getDate())) { years--; }
        return years;
      };

      vm.time = function (t) { return t ? String(t).slice(0, 5) : ''; };

      vm.percentClass = function (percent) {
        if (percent >= 75) { return 'good'; }
        if (percent >= 50) { return 'mid'; }
        return 'bad';
      };

      vm.statusClass = function (status) {
        return status === 'Present' ? 'good' : (status === 'Late' ? 'mid' : 'bad');
      };

      vm.donut = function (percent) {
        var p = Math.max(0, Math.min(100, percent || 0));
        return { background: 'conic-gradient(#159B75 0 ' + p + '%, #e4f4ec 0)' };
      };

      vm.print = function () { $window.print(); };

      // ---------- data loading ----------
      function fetchProfile() {
        if (mode === 'student') { return PortalService.student($routeParams.id); }
        if (mode === 'teacher') { return PortalService.teacher($routeParams.id); }
        return PortalService.me();
      }

      // One failed side request must not blank the whole page
      function safe(promise) {
        return promise.catch(function () { vm.warning = 'Some academic details could not be loaded.'; return []; });
      }

      function byId(list, key) {
        var map = {};
        (list || []).forEach(function (item) { map[item[key]] = item; });
        return map;
      }

      function loadAcademics(studentId) {
        return $q.all({
          marks: safe(MarksService.byStudent(studentId)),
          attendance: safe(AttendanceService.byStudent(studentId)),
          timetable: safe(TimetableService.byStudent(studentId)),
          exams: safe(ExamService.getAll()),
          subjects: safe(SubjectService.getAll()),
          teachers: safe(TeacherService.getAll())
        }).then(function (r) {
          var exams = byId(r.exams, 'examinationId');
          var subjects = byId(r.subjects, 'subjectId');
          var teachers = byId(r.teachers, 'teacherId');

          vm.marks = r.marks.map(function (m) {
            var exam = exams[m.examinationId] || {};
            var subject = subjects[exam.subjectId] || {};
            return {
              examName: exam.examName || ('Exam #' + m.examinationId),
              subjectName: subject.subjectName || '',
              marksObtained: m.marksObtained,
              totalMarks: m.totalMarks,
              percentage: m.percentage,
              grade: m.grade
            };
          });

          if (vm.marks.length) {
            var sum = vm.marks.reduce(function (s, m) { return s + (m.percentage || 0); }, 0);
            vm.average = Math.round(sum / vm.marks.length * 10) / 10;
          }

          vm.attendanceRecords = r.attendance.map(function (a) {
            return {
              date: a.attendanceDate,
              subjectName: (subjects[a.subjectId] || {}).subjectName || ('Subject #' + a.subjectId),
              status: a.status
            };
          });

          var present = 0, absent = 0, late = 0;
          vm.attendanceRecords.forEach(function (a) {
            if (a.status === 'Present') { present++; } else if (a.status === 'Late') { late++; } else { absent++; }
          });
          var total = vm.attendanceRecords.length;
          vm.attendance = {
            total: total, present: present, absent: absent, late: late,
            percent: total ? Math.round((present + late) * 1000 / total) / 10 : 0
          };

          var grouped = {};
          r.timetable.forEach(function (t) {
            (grouped[t.dayOfWeek] = grouped[t.dayOfWeek] || []).push({
              start: t.startTime,
              end: t.endTime,
              subjectName: (subjects[t.subjectId] || {}).subjectName || ('Subject #' + t.subjectId),
              teacherName: (teachers[t.teacherId] || {}).name || ''
            });
          });
          vm.timetableDays = DAYS.filter(function (d) { return grouped[d]; }).map(function (d) {
            return { day: d, slots: grouped[d].sort(function (a, b) { return String(a.start).localeCompare(String(b.start)); }) };
          });
        });
      }

      vm.load = function () {
        vm.loading = true;
        vm.error = null;
        vm.warning = null;

        return fetchProfile().then(function (full) {
          vm.full = full;
          vm.p = full.profile;
          vm.subjects = full.subjects || [];
          vm.related = full.related || [];

          if (vm.p.studentId) { return loadAcademics(vm.p.studentId); }
        }).catch(function (err) {
          vm.error = messageFrom(err, 'Could not load the profile.');
        }).finally(function () {
          vm.loading = false;
        });
      };

      vm.load();
    }]);
})();
