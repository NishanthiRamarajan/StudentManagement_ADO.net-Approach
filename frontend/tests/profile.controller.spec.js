describe('ProfileController', function () {
  var API = TestUtils.API, $controller, $httpBackend, $rootScope, $compile, $routeParams;

  var STUDENT = {
    profile: { userId: 5, name: 'Asha Kumar', dob: '2004-05-10T00:00:00', email: 'asha@test.com', role: 'Student',
               studentId: 7, registerNumber: 'REG2301', year: 2, department: 'CSE' },
    subjects: [{ subjectId: 1, subjectCode: 'CS101', subjectName: 'Programming', department: 'CSE', semester: 1 }],
    related: [{ id: 3, name: 'Meena Iyer', email: 'meena@test.com', department: 'CSE', number: 'EMP101' }]
  };

  function setup(routeMode) {
    module('smApp', function ($provide) {
      $provide.value('$route', routeMode ? { current: { mode: routeMode } } : {});
    });
    inject(function (_$controller_, _$httpBackend_, _$rootScope_, _$compile_, _$routeParams_) {
      $controller = _$controller_; $httpBackend = _$httpBackend_; $rootScope = _$rootScope_;
      $compile = _$compile_; $routeParams = _$routeParams_;
    });
    TestUtils.clearSession();
  }

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TestUtils.clearSession();
  });

  // the academic side requests made once the profile says "this is a student"
  function expectAcademics(opts) {
    opts = opts || {};
    $httpBackend.expectGET(API + '/marks/student/7').respond(opts.marksStatus || 200, opts.marks || [
      { markId: 1, studentId: 7, examinationId: 1, marksObtained: 80, totalMarks: 100, percentage: 80, grade: 'A' },
      { markId: 2, studentId: 7, examinationId: 2, marksObtained: 30, totalMarks: 50, percentage: 60, grade: 'B' }
    ]);
    $httpBackend.expectGET(API + '/attendance/student/7').respond([
      { attendanceId: 1, studentId: 7, subjectId: 1, attendanceDate: '2026-12-01T00:00:00', status: 'Present' },
      { attendanceId: 2, studentId: 7, subjectId: 1, attendanceDate: '2026-12-02T00:00:00', status: 'Late' },
      { attendanceId: 3, studentId: 7, subjectId: 1, attendanceDate: '2026-12-03T00:00:00', status: 'Absent' },
      { attendanceId: 4, studentId: 7, subjectId: 1, attendanceDate: '2026-12-04T00:00:00', status: 'Present' }
    ]);
    $httpBackend.expectGET(API + '/timetable/student/7').respond([
      { timetableId: 1, studentId: 7, teacherId: 3, subjectId: 1, dayOfWeek: 'Tuesday', startTime: '11:00:00', endTime: '12:00:00' },
      { timetableId: 2, studentId: 7, teacherId: 3, subjectId: 1, dayOfWeek: 'Monday', startTime: '09:00:00', endTime: '10:00:00' }
    ]);
    $httpBackend.expectGET(API + '/examinations').respond([
      { examinationId: 1, subjectId: 1, examName: 'Midterm', totalMarks: 100 },
      { examinationId: 2, subjectId: 1, examName: 'Unit Test', totalMarks: 50 }
    ]);
    $httpBackend.expectGET(API + '/subjects').respond([{ subjectId: 1, subjectCode: 'CS101', subjectName: 'Programming' }]);
    $httpBackend.expectGET(API + '/teacher').respond([{ teacherId: 3, name: 'Meena Iyer' }]);
  }

  describe('own profile (Student)', function () {
    beforeEach(function () { setup(); TestUtils.loginAs('Student', 'Asha Kumar'); });

    it('loads the profile, subjects and mentors', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(STUDENT);
      expectAcademics();

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.isOwn).toBe(true);
      expect(vm.p.name).toBe('Asha Kumar');
      expect(vm.subjects.length).toBe(1);
      expect(vm.related[0].name).toBe('Meena Iyer');
      expect(vm.error).toBeNull();
    });

    it('works out average marks and attaches exam / subject names', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(STUDENT);
      expectAcademics();

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.marks.length).toBe(2);
      expect(vm.marks[0].examName).toBe('Midterm');
      expect(vm.marks[0].subjectName).toBe('Programming');
      expect(vm.average).toBe(70);
    });

    it('summarises attendance (present + late count as attended)', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(STUDENT);
      expectAcademics();

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.attendance).toEqual({ total: 4, present: 2, absent: 1, late: 1, percent: 75 });
    });

    it('groups the timetable by weekday in calendar order', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(STUDENT);
      expectAcademics();

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.timetableDays.map(function (d) { return d.day; })).toEqual(['Monday', 'Tuesday']);
      expect(vm.timetableDays[0].slots[0].teacherName).toBe('Meena Iyer');
    });

    it('shows a warning but keeps the profile when one side request fails', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(STUDENT);
      expectAcademics({ marksStatus: 500, marks: { message: 'A database error occurred.' } });

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.p.name).toBe('Asha Kumar');
      expect(vm.warning).toMatch(/could not be loaded/i);
      expect(vm.marks).toEqual([]);
      expect(vm.average).toBeNull();
    });

    it('reports an error when the profile itself fails (500)', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(500, { message: 'A database error occurred.' });

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.p).toBeNull();
      expect(vm.error).toBe('A database error occurred.');
    });

    it('renders the identity card, marks and attendance in the real view', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(STUDENT);
      expectAcademics();

      var scope = $rootScope.$new();
      scope.vm = $controller('ProfileController', { $scope: scope });
      $httpBackend.flush();

      var dom = $compile('<div>' + TestUtils.loadTemplate('profile.html') + '</div>')(scope);
      scope.$digest();

      var text = dom[0].textContent;
      expect(dom[0].querySelector('.id-card')).not.toBeNull();
      expect(text).toContain('Asha Kumar');
      expect(text).toContain('REG2301');
      expect(text).toContain('Midterm');
      expect(text).toContain('Meena Iyer');
    });

    it('helper: initials, status colours and percent colours', function () {
      $httpBackend.expectGET(API + '/profile/me').respond(500, {});
      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.initials('Asha Kumar')).toBe('AK');
      expect(vm.initials('')).toBe('?');
      expect(vm.statusClass('Present')).toBe('good');
      expect(vm.statusClass('Late')).toBe('mid');
      expect(vm.statusClass('Absent')).toBe('bad');
      expect(vm.percentClass(80)).toBe('good');
      expect(vm.percentClass(55)).toBe('mid');
      expect(vm.percentClass(20)).toBe('bad');
      expect(vm.time('09:00:00')).toBe('09:00');
    });
  });

  describe('opened from a list (Teacher viewing a student)', function () {
    it('requests /profile/student/{id}', function () {
      setup('student');
      TestUtils.loginAs('Teacher', 'Meena');
      $routeParams.id = '7';

      $httpBackend.expectGET(API + '/profile/student/7').respond(STUDENT);
      expectAcademics();

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.isOwn).toBe(false);
      expect(vm.p.studentId).toBe(7);
    });

    it('a Student opening somebody else gets a 403 message', function () {
      setup('student');
      TestUtils.loginAs('Student', 'Asha');
      $routeParams.id = '99';

      $httpBackend.expectGET(API + '/profile/student/99').respond(403, '');

      var vm = $controller('ProfileController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.p).toBeNull();
      expect(vm.error).toBe('Could not load the profile.');
    });
  });

  describe('teacher profile', function () {
    it('requests /profile/teacher/{id} and shows subjects and mentees, no student sections', function () {
      setup('teacher');
      TestUtils.loginAs('Student', 'Asha');
      $routeParams.id = '3';

      $httpBackend.expectGET(API + '/profile/teacher/3').respond({
        profile: { userId: 2, name: 'Meena Iyer', dob: '1985-03-12T00:00:00', email: 'm@test.com', role: 'Teacher',
                   teacherId: 3, employeeNumber: 'EMP101', department: 'CSE' },
        subjects: [{ subjectCode: 'CS101', subjectName: 'Programming' }],
        related: [{ id: 7, name: 'Asha Kumar', email: 'a@test.com', department: 'CSE', number: 'REG2301' }]
      });

      var scope = $rootScope.$new();
      scope.vm = $controller('ProfileController', { $scope: scope });
      $httpBackend.flush();

      expect(scope.vm.p.teacherId).toBe(3);
      expect(scope.vm.marks).toEqual([]);

      var dom = $compile('<div>' + TestUtils.loadTemplate('profile.html') + '</div>')(scope);
      scope.$digest();
      expect(dom[0].textContent).toContain('Subjects taught');
      expect(dom[0].textContent).toContain('Mentored students');
      expect(dom[0].textContent).not.toContain('Weekly timetable');
    });
  });
});
