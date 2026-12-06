describe('Auth controllers', function () {
  var $controller, $httpBackend, $location, $rootScope, API = TestUtils.API;

  beforeEach(module('smApp', function ($provide) {
    $provide.value('$route', {});
  }));

  beforeEach(inject(function (_$controller_, _$httpBackend_, _$location_, _$rootScope_) {
    TestUtils.clearSession();
    $controller = _$controller_;
    $httpBackend = _$httpBackend_;
    $location = _$location_;
    $rootScope = _$rootScope_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TestUtils.clearSession();
  });

  describe('LoginController', function () {
    it('success: stores the token and goes to /home', function () {
      var vm = $controller('LoginController', { $scope: $rootScope.$new() });
      vm.credentials = { email: 'm@test.com', password: 'Password@1' };
      $httpBackend.expectPOST(API + '/auth/login').respond(200, { token: TestUtils.makeToken('Teacher'), mustChangePassword: false });

      vm.login();
      expect(vm.loading).toBe(true);
      $httpBackend.flush();

      expect($location.path()).toBe('/home');
      expect(vm.error).toBeNull();
      expect(vm.loading).toBe(false);
    });

    it('temporary password: redirects to /change-password', function () {
      var vm = $controller('LoginController', { $scope: $rootScope.$new() });
      $httpBackend.expectPOST(API + '/auth/login').respond(200, { token: TestUtils.makeToken('Teacher'), mustChangePassword: true });

      vm.login();
      $httpBackend.flush();

      expect($location.path()).toBe('/change-password');
    });

    it('failure (401): shows the API message and stays on the page', function () {
      var vm = $controller('LoginController', { $scope: $rootScope.$new() });
      $httpBackend.expectPOST(API + '/auth/login').respond(401, { message: 'Invalid email or password' });

      vm.login();
      $httpBackend.flush();

      expect(vm.error).toBe('Invalid email or password');
      expect(sessionStorage.getItem('sm_token')).toBeNull();
    });
  });

  describe('RegisterController', function () {
    it('offers only Student and Teacher designations', function () {
      var vm = $controller('RegisterController', { $scope: $rootScope.$new() });
      expect(vm.designations).toEqual(['Student', 'Teacher']);
    });

    it('success: posts the form and redirects to /login', function () {
      var vm = $controller('RegisterController', { $scope: $rootScope.$new() });
      vm.model = { name: 'Asha', dob: '2004-05-10', designation: 'Student', email: 'a@test.com', password: 'Password@1' };
      $httpBackend.expectPOST(API + '/auth/register', vm.model).respond(201, { message: 'Registration successful. Please log in.' });

      vm.register();
      $httpBackend.flush();

      expect(vm.success).toMatch(/successful/i);
      expect($location.path()).toBe('/login');
    });

    it('failure (409 duplicate email): shows the message', function () {
      var vm = $controller('RegisterController', { $scope: $rootScope.$new() });
      $httpBackend.expectPOST(API + '/auth/register').respond(409, { message: 'Email or number already registered.' });

      vm.register();
      $httpBackend.flush();

      expect(vm.error).toBe('Email or number already registered.');
    });

    it('failure (400 validation): shows the first validation message', function () {
      var vm = $controller('RegisterController', { $scope: $rootScope.$new() });
      $httpBackend.expectPOST(API + '/auth/register').respond(400, { errors: { Password: ['Password must be at least 8 characters.'] } });

      vm.register();
      $httpBackend.flush();

      expect(vm.error).toBe('Password must be at least 8 characters.');
    });
  });

  describe('ChangePasswordController', function () {
    it('success: logs out and sends the user to /login', function () {
      TestUtils.loginAs('Teacher');
      var vm = $controller('ChangePasswordController', { $scope: $rootScope.$new() });
      $httpBackend.expectPOST(API + '/auth/change-password').respond(200, { message: 'Password changed successfully. Please log in again.' });

      vm.submit();
      $httpBackend.flush();

      expect(vm.success).toMatch(/changed/i);
      expect(sessionStorage.getItem('sm_token')).toBeNull();
      expect($location.path()).toBe('/login');
    });

    it('failure (400): shows the error', function () {
      TestUtils.loginAs('Teacher');
      var vm = $controller('ChangePasswordController', { $scope: $rootScope.$new() });
      $httpBackend.expectPOST(API + '/auth/change-password').respond(400, { message: 'Current password is incorrect or new password is invalid' });

      vm.submit();
      $httpBackend.flush();

      expect(vm.error).toMatch(/incorrect/i);
    });
  });
});
