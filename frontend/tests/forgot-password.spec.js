describe('Forgot / reset password', function () {
  var API = TestUtils.API, $controller, $httpBackend, $rootScope, $location, $compile, AuthService;

  beforeEach(module('smApp', function ($provide) { $provide.value('$route', {}); }));

  beforeEach(inject(function (_$controller_, _$httpBackend_, _$rootScope_, _$location_, _$compile_, _AuthService_) {
    TestUtils.clearSession();
    $controller = _$controller_; $httpBackend = _$httpBackend_; $rootScope = _$rootScope_;
    $location = _$location_; $compile = _$compile_; AuthService = _AuthService_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TestUtils.clearSession();
  });

  describe('AuthService', function () {
    it('forgotPassword posts the email to the API', function () {
      $httpBackend.expectPOST(API + '/auth/forgot-password', { email: 'a@test.com' })
        .respond(200, { message: 'If an account exists...' });

      var result;
      AuthService.forgotPassword('a@test.com').then(function (d) { result = d; });
      $httpBackend.flush();

      expect(result.message).toMatch(/If an account exists/);
    });

    it('resetPassword posts the token and passwords', function () {
      var model = { token: 'abc', newPassword: 'NewPassword@1', confirmNewPassword: 'NewPassword@1' };
      $httpBackend.expectPOST(API + '/auth/reset-password', model).respond(200, { message: 'Password reset successfully.' });

      var result;
      AuthService.resetPassword(model).then(function (d) { result = d; });
      $httpBackend.flush();

      expect(result.message).toMatch(/reset successfully/);
    });

    it('resetPassword rejects with 400 for an invalid or expired token', function () {
      $httpBackend.expectPOST(API + '/auth/reset-password').respond(400, { message: 'invalid' });

      var status;
      AuthService.resetPassword({}).catch(function (e) { status = e.status; });
      $httpBackend.flush();

      expect(status).toBe(400);
    });
  });

  describe('ForgotPasswordController', function () {
    it('shows the generic confirmation message', function () {
      $httpBackend.expectPOST(API + '/auth/forgot-password').respond(200, { message: 'If an account exists for that email, a password reset link has been sent.', developmentLink: null });

      var vm = $controller('ForgotPasswordController', { $scope: $rootScope.$new() });
      vm.email = 'a@test.com';
      vm.submit();
      expect(vm.loading).toBe(true);
      $httpBackend.flush();

      expect(vm.message).toMatch(/If an account exists/);
      expect(vm.developmentLink).toBeNull();
      expect(vm.loading).toBe(false);
    });

    it('shows the development link when the API returns one (no SMTP configured)', function () {
      $httpBackend.expectPOST(API + '/auth/forgot-password').respond(200, { message: 'sent', developmentLink: 'http://localhost:4200/#!/reset-password?token=abc' });

      var scope = $rootScope.$new();
      scope.vm = $controller('ForgotPasswordController', { $scope: scope });
      scope.vm.email = 'a@test.com';
      scope.vm.submit();
      $httpBackend.flush();

      var dom = $compile('<div>' + TestUtils.loadTemplate('forgot-password.html') + '</div>')(scope);
      scope.$digest();

      expect(dom[0].querySelector('#dev-link')).not.toBeNull();
      expect(dom[0].querySelector('#dev-link a').getAttribute('href')).toBe('http://localhost:4200/#!/reset-password?token=abc');
    });

    it('does not render the development box when there is no link', function () {
      var scope = $rootScope.$new();
      scope.vm = $controller('ForgotPasswordController', { $scope: scope });

      var dom = $compile('<div>' + TestUtils.loadTemplate('forgot-password.html') + '</div>')(scope);
      scope.$digest();

      expect(dom[0].querySelector('#dev-link')).toBeNull();
    });

    it('shows an error message when the request fails (500)', function () {
      $httpBackend.expectPOST(API + '/auth/forgot-password').respond(500, { message: 'An unexpected error occurred.' });

      var vm = $controller('ForgotPasswordController', { $scope: $rootScope.$new() });
      vm.email = 'a@test.com';
      vm.submit();
      $httpBackend.flush();

      expect(vm.error).toBe('An unexpected error occurred.');
      expect(vm.message).toBeNull();
    });

    it('shows validation errors from the API (invalid email -> 400)', function () {
      $httpBackend.expectPOST(API + '/auth/forgot-password').respond(400, { errors: { Email: ['The Email field is not a valid e-mail address.'] } });

      var vm = $controller('ForgotPasswordController', { $scope: $rootScope.$new() });
      vm.email = 'bad';
      vm.submit();
      $httpBackend.flush();

      expect(vm.error).toMatch(/not a valid e-mail/);
    });
  });

  describe('ResetPasswordController', function () {
    it('reads the token from the link', function () {
      $location.search('token', 'abc.def.ghi');

      var vm = $controller('ResetPasswordController', { $scope: $rootScope.$new() });

      expect(vm.token).toBe('abc.def.ghi');
      expect(vm.error).toBeNull();
    });

    it('a link without a token shows an error and sends nothing', function () {
      var vm = $controller('ResetPasswordController', { $scope: $rootScope.$new() });
      vm.submit();

      expect(vm.token).toBe('');
      expect(vm.error).toMatch(/incomplete/);
      // verifyNoOutstandingRequest (afterEach) proves no HTTP call was made
    });

    it('success: sends token + passwords and reports success', function () {
      $location.search('token', 'abc');
      $httpBackend.expectPOST(API + '/auth/reset-password', {
        token: 'abc', newPassword: 'NewPassword@1', confirmNewPassword: 'NewPassword@1'
      }).respond(200, { message: 'Password reset successfully. Please log in with your new password.' });

      var vm = $controller('ResetPasswordController', { $scope: $rootScope.$new() });
      vm.model = { newPassword: 'NewPassword@1', confirmNewPassword: 'NewPassword@1' };
      vm.submit();
      $httpBackend.flush();

      expect(vm.success).toMatch(/Password reset successfully/);
      expect(vm.error).toBeNull();
      expect(vm.model.newPassword).toBe('');
    });

    it('failure (400, expired or used link): shows the API message', function () {
      $location.search('token', 'expired');
      $httpBackend.expectPOST(API + '/auth/reset-password').respond(400, { message: 'This reset link is invalid or has expired. Please request a new one.' });

      var vm = $controller('ResetPasswordController', { $scope: $rootScope.$new() });
      vm.model = { newPassword: 'NewPassword@1', confirmNewPassword: 'NewPassword@1' };
      vm.submit();
      $httpBackend.flush();

      expect(vm.error).toMatch(/invalid or has expired/);
      expect(vm.success).toBeNull();
    });

    it('the view hides the form when the link has no token', function () {
      var scope = $rootScope.$new();
      scope.vm = $controller('ResetPasswordController', { $scope: scope });

      var dom = $compile('<div>' + TestUtils.loadTemplate('reset-password.html') + '</div>')(scope);
      scope.$digest();

      expect(dom[0].querySelector('form')).toBeNull();
      expect(dom[0].querySelector('#reset-error')).not.toBeNull();
    });

    it('the view shows the form with a token and flags mismatching passwords', function () {
      $location.search('token', 'abc');
      var scope = $rootScope.$new();
      scope.vm = $controller('ResetPasswordController', { $scope: scope });
      scope.vm.model = { newPassword: 'NewPassword@1', confirmNewPassword: 'Different@1' };

      var dom = $compile('<div>' + TestUtils.loadTemplate('reset-password.html') + '</div>')(scope);
      scope.$digest();

      expect(dom[0].querySelector('form')).not.toBeNull();
      expect(dom[0].querySelector('#mismatch')).not.toBeNull();
      expect(dom[0].querySelector('button[type=submit]').disabled).toBe(true);
    });
  });

  it('the login page links to "Forgot your password?"', function () {
    var scope = $rootScope.$new();
    scope.vm = $controller('LoginController', { $scope: scope });

    var dom = $compile('<div>' + TestUtils.loadTemplate('login.html') + '</div>')(scope);
    scope.$digest();

    expect(dom[0].querySelector('#forgot-link').getAttribute('href')).toBe('#!/forgot-password');
  });
});
