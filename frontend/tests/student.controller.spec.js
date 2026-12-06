describe('StudentController', function () {
  var $controller, $httpBackend, $rootScope, $compile, API = TestUtils.API;
  var STUDENTS = [
    { studentId: 1, name: 'Asha', email: 'asha@test.com', registerNumber: 'R1', department: 'CSE', year: 2 },
    { studentId: 2, name: 'Ravi', email: 'ravi@test.com', registerNumber: 'R2', department: 'ECE', year: 1 }
  ];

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

  function createController(role) {
    TestUtils.loginAs(role);
    var scope = $rootScope.$new();
    var vm = $controller('StudentController', { $scope: scope });
    return { vm: vm, scope: scope };
  }

  // ---------------- successful / failed API responses ----------------

  it('loads and binds students on a successful API response', function () {
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);

    var ctrl = createController('Teacher');
    expect(ctrl.vm.loading).toBe(true);
    $httpBackend.flush();

    expect(ctrl.vm.students.length).toBe(2);
    expect(ctrl.vm.students[0].name).toBe('Asha');
    expect(ctrl.vm.loading).toBe(false);
    expect(ctrl.vm.error).toBeNull();
  });

  it('shows the server message when loading fails (500)', function () {
    $httpBackend.expectGET(API + '/student').respond(500, { message: 'A database error occurred.' });

    var ctrl = createController('Teacher');
    $httpBackend.flush();

    expect(ctrl.vm.students).toEqual([]);
    expect(ctrl.vm.error).toBe('A database error occurred.');
    expect(ctrl.vm.loading).toBe(false);
  });

  it('falls back to a default error message when the server sends none', function () {
    $httpBackend.expectGET(API + '/student').respond(500, '');

    var ctrl = createController('Teacher');
    $httpBackend.flush();

    expect(ctrl.vm.error).toBe('Failed to load students.');
  });

  it('Teacher: save() creates a student, reloads the list and reports success', function () {
    $httpBackend.expectGET(API + '/student').respond(200, []);
    var ctrl = createController('Teacher');
    $httpBackend.flush();

    ctrl.vm.startAdd();
    ctrl.vm.form.name = 'New Student';

    $httpBackend.expectPOST(API + '/student').respond(201, { message: 'Student created successfully!', studentId: 9 });
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);
    ctrl.vm.save();
    $httpBackend.flush();

    expect(ctrl.vm.success).toBe('Student created successfully!');
    expect(ctrl.vm.form).toBeNull();
    expect(ctrl.vm.students.length).toBe(2);
  });

  it('Teacher: duplicate email (409) is shown as an error and the form stays open', function () {
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);
    var ctrl = createController('Teacher');
    $httpBackend.flush();

    ctrl.vm.startAdd();
    $httpBackend.expectPOST(API + '/student').respond(409, { message: 'Email or Register Number already exists.' });
    ctrl.vm.save();
    $httpBackend.flush();

    expect(ctrl.vm.error).toBe('Email or Register Number already exists.');
    expect(ctrl.vm.form).not.toBeNull();
  });

  it('Teacher: remove() deletes and reloads', function () {
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);
    var ctrl = createController('Teacher');
    $httpBackend.flush();

    $httpBackend.expectDELETE(API + '/student/1').respond(200, { message: 'Student deleted successfully!' });
    $httpBackend.expectGET(API + '/student').respond(200, [STUDENTS[1]]);
    ctrl.vm.remove(STUDENTS[0]);
    $httpBackend.flush();

    expect(ctrl.vm.success).toBe('Student deleted successfully!');
    expect(ctrl.vm.students.length).toBe(1);
  });

  it('Teacher: remove() failure (404) shows the API message', function () {
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);
    var ctrl = createController('Teacher');
    $httpBackend.flush();

    $httpBackend.expectDELETE(API + '/student/1').respond(404, { message: 'Student not found.' });
    ctrl.vm.remove(STUDENTS[0]);
    $httpBackend.flush();

    expect(ctrl.vm.error).toBe('Student not found.');
  });

  // ---------------- role-based behaviour (Student vs Teacher) ----------------

  it('Student: canModify() is false and write actions do nothing', function () {
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);
    var ctrl = createController('Student');
    $httpBackend.flush();

    expect(ctrl.vm.canModify()).toBe(false);

    ctrl.vm.startAdd();
    ctrl.vm.startEdit(STUDENTS[0]);
    ctrl.vm.remove(STUDENTS[0]);
    ctrl.vm.save();

    expect(ctrl.vm.form).toBeNull();
    // verifyNoOutstandingRequest (afterEach) proves no HTTP call was made
  });

  it('Teacher: canModify() is true and startEdit() opens the form', function () {
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);
    var ctrl = createController('Teacher');
    $httpBackend.flush();

    expect(ctrl.vm.canModify()).toBe(true);

    ctrl.vm.startEdit(STUDENTS[1]);
    expect(ctrl.vm.editingId).toBe(2);
    expect(ctrl.vm.form.name).toBe('Ravi');
  });

  // ---------------- role-based UI rendering (real students.html) ----------------

  function render(role) {
    $httpBackend.expectGET(API + '/student').respond(200, STUDENTS);
    var ctrl = createController(role);
    $httpBackend.flush();

    ctrl.scope.vm = ctrl.vm;
    var element = $compile('<div>' + TestUtils.loadTemplate('students.html') + '</div>')(ctrl.scope);
    ctrl.scope.$digest();
    return element[0];
  }

  it('Student view: no Add / Edit / Delete controls, read-only notice shown', function () {
    var dom = render('Student');

    expect(dom.querySelector('#add-btn')).toBeNull();
    expect(dom.querySelectorAll('.edit-btn').length).toBe(0);
    expect(dom.querySelectorAll('.delete-btn').length).toBe(0);
    expect(dom.querySelector('#readonly-note')).not.toBeNull();
    expect(dom.querySelectorAll('tbody tr').length).toBe(2); // data is still visible (read)
  });

  it('Teacher view: Add / Edit / Delete controls are rendered', function () {
    var dom = render('Teacher');

    expect(dom.querySelector('#add-btn')).not.toBeNull();
    expect(dom.querySelectorAll('.edit-btn').length).toBe(2);
    expect(dom.querySelectorAll('.delete-btn').length).toBe(2);
    expect(dom.querySelector('#readonly-note')).toBeNull();
  });

  it('shows the error banner in the view when the API call fails', function () {
    $httpBackend.expectGET(API + '/student').respond(500, { message: 'A database error occurred.' });
    var ctrl = createController('Teacher');
    $httpBackend.flush();

    ctrl.scope.vm = ctrl.vm;
    var el = $compile('<div>' + TestUtils.loadTemplate('students.html') + '</div>')(ctrl.scope);
    ctrl.scope.$digest();

    var banner = el[0].querySelector('#list-error');
    expect(banner).not.toBeNull();
    expect(banner.textContent).toContain('A database error occurred.');
  });
});
