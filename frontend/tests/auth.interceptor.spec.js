describe('AuthInterceptor (HTTP interceptor)', function () {
  var $http, $httpBackend, $location, $rootScope;

  beforeEach(module('smApp', function ($provide) {
    $provide.value('$route', {});
  }));

  beforeEach(inject(function (_$http_, _$httpBackend_, _$location_, _$rootScope_) {
    TestUtils.clearSession();
    $http = _$http_;
    $httpBackend = _$httpBackend_;
    $location = _$location_;
    $rootScope = _$rootScope_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TestUtils.clearSession();
  });

  it('adds the Bearer token to outgoing requests', function () {
    var token = TestUtils.makeToken('Teacher');
    sessionStorage.setItem('sm_token', token);

    $httpBackend.expectGET('/anything', function (headers) {
      return headers.Authorization === 'Bearer ' + token;
    }).respond(200, {});

    $http.get('/anything');
    $httpBackend.flush();
  });

  it('sends no Authorization header when there is no token', function () {
    $httpBackend.expectGET('/anything', function (headers) {
      return headers.Authorization === undefined;
    }).respond(200, {});

    $http.get('/anything');
    $httpBackend.flush();
  });

  it('on 401 with a stored token: clears the session and redirects to /login', function () {
    sessionStorage.setItem('sm_token', TestUtils.makeToken('Student'));
    $location.path('/students');
    $httpBackend.expectGET('/secure').respond(401, {});

    $http.get('/secure').catch(angular.noop);
    $httpBackend.flush();

    expect(sessionStorage.getItem('sm_token')).toBeNull();
    expect($location.path()).toBe('/login');
    expect($rootScope.authError).toMatch(/session has expired/i);
  });

  it('on 403: shows a permission message and keeps the session', function () {
    sessionStorage.setItem('sm_token', TestUtils.makeToken('Student'));
    $httpBackend.expectDELETE('/secure/1').respond(403, {});

    var status;
    $http.delete('/secure/1').catch(function (r) { status = r.status; });
    $httpBackend.flush();

    expect(status).toBe(403);
    expect($rootScope.authError).toMatch(/permission/i);
    expect(sessionStorage.getItem('sm_token')).not.toBeNull();
  });
});
