describe('TeacherController and SubjectController', function () {
  var $controller, $httpBackend, $rootScope, $compile, API = TestUtils.API;

  beforeEach(module('smApp', function ($provide) {
    $provide.value('$route', {});
  }));

  beforeEach(inject(function (_$controller_, _$httpBackend_, _$rootScope_, _$compile_) {
    TestUtils.clearSession();
    $controller = _$controller_;
    $httpBackend = _$httpBackend_;
    $rootScope = _$rootScope_;
    $compile = _$compile_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TestUtils.clearSession();
  });

  function make(name, role) {
    TestUtils.loginAs(role);
    var scope = $rootScope.$new();
    var vm = $controller(name, { $scope: scope });
    scope.vm = vm;
    return { vm: vm, scope: scope };
  }

  function render(template, ctrl) {
    var el = $compile('<div>' + TestUtils.loadTemplate(template) + '</div>')(ctrl.scope);
    ctrl.scope.$digest();
    return el[0];
  }

  describe('TeacherController', function () {
    var TEACHERS = [{ teacherId: 1, name: 'Meena', email: 'm@test.com', employeeNumber: 'E1', department: 'CSE' }];

    it('binds teachers on success', function () {
      $httpBackend.expectGET(API + '/teacher').respond(200, TEACHERS);
      var c = make('TeacherController', 'Teacher');
      $httpBackend.flush();
      expect(c.vm.teachers).toEqual(TEACHERS);
    });

    it('sets an error message on failure', function () {
      $httpBackend.expectGET(API + '/teacher').respond(500, { message: 'A database error occurred.' });
      var c = make('TeacherController', 'Teacher');
      $httpBackend.flush();
      expect(c.vm.error).toBe('A database error occurred.');
    });

    function assertNoWriteControls(dom) {
      expect(dom.querySelector('#add-btn')).toBeNull();
      expect(dom.querySelectorAll('.edit-btn').length).toBe(0);
      expect(dom.querySelectorAll('.delete-btn').length).toBe(0);
    }

    it('Student: read-only, no write controls in the view', function () {
      $httpBackend.expectGET(API + '/teacher').respond(200, TEACHERS);
      var c = make('TeacherController', 'Student');
      $httpBackend.flush();

      var dom = render('teachers.html', c);
      expect(c.vm.canModify()).toBe(false);
      assertNoWriteControls(dom);
    });

    it('Teacher cannot edit Teachers: no add/edit/delete controls and write actions do nothing', function () {
      $httpBackend.expectGET(API + '/teacher').respond(200, TEACHERS);
      var c = make('TeacherController', 'Teacher');
      $httpBackend.flush();

      var dom = render('teachers.html', c);
      expect(c.vm.canModify()).toBe(false);
      assertNoWriteControls(dom);
      expect(dom.querySelector('#readonly-note')).not.toBeNull();

      c.vm.startAdd();
      c.vm.startEdit(TEACHERS[0]);
      c.vm.remove(TEACHERS[0]);
      expect(c.vm.form).toBeNull();
      // verifyNoOutstandingRequest (afterEach) proves no HTTP call was made
    });

    it('Admin: full CRUD controls on the teachers page', function () {
      $httpBackend.expectGET(API + '/teacher').respond(200, TEACHERS);
      var c = make('TeacherController', 'Admin');
      $httpBackend.flush();

      var dom = render('teachers.html', c);
      expect(c.vm.canModify()).toBe(true);
      expect(dom.querySelector('#add-btn')).not.toBeNull();
      expect(dom.querySelectorAll('.edit-btn').length).toBe(1);
      expect(dom.querySelectorAll('.delete-btn').length).toBe(1);
    });

    it('Admin: delete removes the teacher and reloads', function () {
      $httpBackend.expectGET(API + '/teacher').respond(200, TEACHERS);
      var c = make('TeacherController', 'Admin');
      $httpBackend.flush();

      $httpBackend.expectDELETE(API + '/teacher/1').respond(200, { message: 'Teacher deleted successfully!' });
      $httpBackend.expectGET(API + '/teacher').respond(200, []);
      c.vm.remove(TEACHERS[0]);
      $httpBackend.flush();

      expect(c.vm.success).toBe('Teacher deleted successfully!');
      expect(c.vm.teachers.length).toBe(0);
    });
  });

  describe('SubjectController', function () {
    var SUBJECTS = [{ subjectId: 1, subjectCode: 'CS101', subjectName: 'Intro', department: 'CSE', semester: 1 }];

    it('binds subjects on success', function () {
      $httpBackend.expectGET(API + '/subjects').respond(200, SUBJECTS);
      var c = make('SubjectController', 'Student');
      $httpBackend.flush();
      expect(c.vm.subjects.length).toBe(1);
    });

    it('Teacher: create subject then reload', function () {
      $httpBackend.expectGET(API + '/subjects').respond(200, []);
      var c = make('SubjectController', 'Teacher');
      $httpBackend.flush();

      c.vm.startAdd();
      c.vm.form.subjectCode = 'CS101';
      $httpBackend.expectPOST(API + '/subjects').respond(201, { message: 'Subject created successfully.' });
      $httpBackend.expectGET(API + '/subjects').respond(200, SUBJECTS);
      c.vm.save();
      $httpBackend.flush();

      expect(c.vm.success).toBe('Subject created successfully.');
      expect(c.vm.subjects.length).toBe(1);
    });

    it('Teacher: duplicate subject code (409) shows an error', function () {
      $httpBackend.expectGET(API + '/subjects').respond(200, SUBJECTS);
      var c = make('SubjectController', 'Teacher');
      $httpBackend.flush();

      c.vm.startAdd();
      $httpBackend.expectPOST(API + '/subjects').respond(409, { message: 'Subject code already exists.' });
      c.vm.save();
      $httpBackend.flush();

      expect(c.vm.error).toBe('Subject code already exists.');
    });

    it('Student view hides Add/Edit/Delete', function () {
      $httpBackend.expectGET(API + '/subjects').respond(200, SUBJECTS);
      var c = make('SubjectController', 'Student');
      $httpBackend.flush();

      var dom = render('subjects.html', c);
      expect(dom.querySelector('#add-btn')).toBeNull();
      expect(dom.querySelectorAll('.edit-btn').length).toBe(0);
      expect(dom.querySelectorAll('.delete-btn').length).toBe(0);
    });
  });
});
