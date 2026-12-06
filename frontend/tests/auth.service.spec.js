describe('AuthService', function () {
  var AuthService, $httpBackend, API = TestUtils.API;

  beforeEach(module('smApp', function ($provide) {
    $provide.value('$route', {}); // no route/template loading in unit tests
  }));

  beforeEach(inject(function (_AuthService_, _$httpBackend_) {
    TestUtils.clearSession();
    AuthService = _AuthService_;
    $httpBackend = _$httpBackend_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TestUtils.clearSession();
  });

  describe('login', function () {
    it('stores the JWT and exposes the role on a successful response', function () {
      var token = TestUtils.makeToken('Teacher', 'Meena');
      $httpBackend.expectPOST(API + '/auth/login', { email: 'm@test.com', password: 'secret123' })
        .respond(200, { token: token, mustChangePassword: false });

      var result;
      AuthService.login({ email: 'm@test.com', password: 'secret123' }).then(function (d) { result = d; });
      $httpBackend.flush();

      expect(result.token).toBe(token);
      expect(AuthService.getToken()).toBe(token);
      expect(AuthService.isLoggedIn()).toBe(true);
      expect(AuthService.role()).toBe('Teacher');
      expect(AuthService.user().name).toBe('Meena');
    });

    it('keeps the JWT in sessionStorage only, never in localStorage', function () {
      var token = TestUtils.makeToken('Student', 'Asha');
      $httpBackend.expectPOST(API + '/auth/login').respond(200, { token: token });

      AuthService.login({ email: 'a@test.com', password: 'x' });
      $httpBackend.flush();

      expect(window.sessionStorage.getItem('sm_token')).toBe(token);
      expect(window.localStorage.getItem('sm_token')).toBeNull();
    });

    it('rejects and stores nothing when the API answers 401', function () {
      $httpBackend.expectPOST(API + '/auth/login').respond(401, { message: 'Invalid email or password' });

      var error;
      AuthService.login({ email: 'x@test.com', password: 'bad' }).catch(function (e) { error = e; });
      $httpBackend.flush();

      expect(error.status).toBe(401);
      expect(error.data.message).toBe('Invalid email or password');
      expect(AuthService.getToken()).toBeNull();
      expect(AuthService.isLoggedIn()).toBe(false);
    });
  });

  describe('register', function () {
    it('posts the registration form to the API', function () {
      var model = { name: 'Asha', dob: '2004-05-10', designation: 'Student', email: 'a@test.com', password: 'Password@1' };
      $httpBackend.expectPOST(API + '/auth/register', model).respond(201, { message: 'ok', role: 'Student' });

      var result;
      AuthService.register(model).then(function (d) { result = d; });
      $httpBackend.flush();

      expect(result.role).toBe('Student');
    });

    it('propagates a 409 duplicate-email error', function () {
      $httpBackend.expectPOST(API + '/auth/register').respond(409, { message: 'Email or number already registered.' });

      var error;
      AuthService.register({}).catch(function (e) { error = e; });
      $httpBackend.flush();

      expect(error.status).toBe(409);
    });
  });

  describe('role helpers (role-based UI)', function () {
    it('Student is read-only', function () {
      TestUtils.loginAs('Student');
      expect(AuthService.isStudent()).toBe(true);
      expect(AuthService.canModify()).toBe(false);
    });

    it('Teacher can modify (full CRUD)', function () {
      TestUtils.loginAs('Teacher');
      expect(AuthService.isStudent()).toBe(false);
      expect(AuthService.canModify()).toBe(true);
    });

    it('Admin can modify', function () {
      TestUtils.loginAs('Admin');
      expect(AuthService.canModify()).toBe(true);
    });

    it('only an Admin can manage Teacher accounts (a Teacher cannot edit Teachers)', function () {
      TestUtils.loginAs('Teacher');
      expect(AuthService.canManageTeachers()).toBe(false);

      TestUtils.loginAs('Admin');
      expect(AuthService.canManageTeachers()).toBe(true);
      expect(AuthService.isAdmin()).toBe(true);

      TestUtils.loginAs('Student');
      expect(AuthService.canManageTeachers()).toBe(false);
    });

    it('nobody can modify when logged out', function () {
      expect(AuthService.canModify()).toBe(false);
      expect(AuthService.role()).toBeNull();
    });
  });

  describe('session handling', function () {
    it('treats an expired token as logged out', function () {
      sessionStorage.setItem('sm_token', TestUtils.makeToken('Teacher', 'Old', -60));
      expect(AuthService.isLoggedIn()).toBe(false);
    });

    it('ignores a malformed token', function () {
      sessionStorage.setItem('sm_token', 'not-a-jwt');
      expect(AuthService.isLoggedIn()).toBe(false);
      expect(AuthService.user()).toBeNull();
    });

    it('logout removes the token', function () {
      TestUtils.loginAs('Teacher');
      AuthService.logout();
      expect(AuthService.getToken()).toBeNull();
      expect(AuthService.isLoggedIn()).toBe(false);
    });
  });
});
