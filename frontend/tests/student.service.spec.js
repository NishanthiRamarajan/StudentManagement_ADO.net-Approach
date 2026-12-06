describe('StudentService', function () {
  var StudentService, $httpBackend, URL = TestUtils.API + '/student';

  beforeEach(module('smApp', function ($provide) {
    $provide.value('$route', {});
  }));

  beforeEach(inject(function (_StudentService_, _$httpBackend_) {
    TestUtils.clearSession();
    StudentService = _StudentService_;
    $httpBackend = _$httpBackend_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
  });

  it('getAll returns the students from a successful API response', function () {
    var students = [{ studentId: 1, name: 'Asha' }, { studentId: 2, name: 'Ravi' }];
    $httpBackend.expectGET(URL).respond(200, students);

    var result;
    StudentService.getAll().then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result).toEqual(students);
  });

  it('getAll rejects with the error response when the API fails (500)', function () {
    $httpBackend.expectGET(URL).respond(500, { message: 'A database error occurred.' });

    var error;
    StudentService.getAll().catch(function (e) { error = e; });
    $httpBackend.flush();

    expect(error.status).toBe(500);
    expect(error.data.message).toBe('A database error occurred.');
  });

  it('getById requests /student/{id}', function () {
    $httpBackend.expectGET(URL + '/5').respond(200, { studentId: 5 });

    var result;
    StudentService.getById(5).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.studentId).toBe(5);
  });

  it('getById rejects with 404 for a missing student', function () {
    $httpBackend.expectGET(URL + '/99').respond(404, { message: 'Student not found.' });

    var status;
    StudentService.getById(99).catch(function (e) { status = e.status; });
    $httpBackend.flush();

    expect(status).toBe(404);
  });

  it('create POSTs the model', function () {
    var model = { name: 'Asha', email: 'a@test.com' };
    $httpBackend.expectPOST(URL, model).respond(201, { studentId: 10 });

    var result;
    StudentService.create(model).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.studentId).toBe(10);
  });

  it('create rejects with 409 on duplicate email', function () {
    $httpBackend.expectPOST(URL).respond(409, { message: 'Email or Register Number already exists.' });

    var error;
    StudentService.create({}).catch(function (e) { error = e; });
    $httpBackend.flush();

    expect(error.status).toBe(409);
  });

  it('update PUTs to /student/{id}', function () {
    $httpBackend.expectPUT(URL + '/3', { name: 'New' }).respond(200, { message: 'Student updated successfully!' });

    var result;
    StudentService.update(3, { name: 'New' }).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.message).toMatch(/updated/);
  });

  it('remove sends DELETE to /student/{id}', function () {
    $httpBackend.expectDELETE(URL + '/3').respond(200, { message: 'Student deleted successfully!' });

    var result;
    StudentService.remove(3).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.message).toMatch(/deleted/);
  });

  it('remove rejects with 403 when a Student tries to delete', function () {
    $httpBackend.expectDELETE(URL + '/3').respond(403, {});

    var status;
    StudentService.remove(3).catch(function (e) { status = e.status; });
    $httpBackend.flush();

    expect(status).toBe(403);
  });
});
