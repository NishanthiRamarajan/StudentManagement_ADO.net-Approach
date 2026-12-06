describe('Home, Search and Nav controllers', function () {
  var API = TestUtils.API, $controller, $httpBackend, $rootScope, $location, $compile;

  beforeEach(module('smApp', function ($provide) { $provide.value('$route', {}); }));

  beforeEach(inject(function (_$controller_, _$httpBackend_, _$rootScope_, _$location_, _$compile_) {
    TestUtils.clearSession();
    $controller = _$controller_; $httpBackend = _$httpBackend_; $rootScope = _$rootScope_;
    $location = _$location_; $compile = _$compile_;
  }));

  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TestUtils.clearSession();
  });

  describe('HomeController (overview)', function () {
    var OVERVIEW = {
      totalStudents: 4, totalTeachers: 2, totalSubjects: 4, totalExaminations: 3,
      averageMarksPercentage: 72.5, attendancePercentage: 88.2,
      studentsByDepartment: [{ name: 'CSE', value: 3 }, { name: 'ECE', value: 1 }],
      averageMarksBySubject: [{ name: 'Programming', value: 71.4 }]
    };

    it('visitors see the landing page and no API call is made', function () {
      var scope = $rootScope.$new();
      scope.vm = $controller('HomeController', { $scope: scope });

      expect(scope.vm.loggedIn).toBe(false);
      var dom = $compile('<div>' + TestUtils.loadTemplate('home.html') + '</div>')(scope);
      scope.$digest();
      expect(dom[0].textContent).toContain('Welcome to the Student Management Portal');
      expect(dom[0].textContent).not.toContain('Welcome back');
    });

    it('logged-in users get the overview numbers', function () {
      TestUtils.loginAs('Teacher', 'Meena');
      $httpBackend.expectGET(API + '/overview').respond(OVERVIEW);

      var scope = $rootScope.$new();
      scope.vm = $controller('HomeController', { $scope: scope });
      $httpBackend.flush();

      expect(scope.vm.overview.totalStudents).toBe(4);

      var dom = $compile('<div>' + TestUtils.loadTemplate('home.html') + '</div>')(scope);
      scope.$digest();
      expect(dom[0].textContent).toContain('Welcome back, Meena');
      expect(dom[0].querySelectorAll('.stat-card').length).toBe(4);
      expect(dom[0].querySelectorAll('.bar-row').length).toBe(3);
    });

    it('shows an error when the overview cannot be loaded', function () {
      TestUtils.loginAs('Student', 'Asha');
      $httpBackend.expectGET(API + '/overview').respond(500, { message: 'A database error occurred.' });

      var vm = $controller('HomeController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.overview).toBeNull();
      expect(vm.error).toBe('A database error occurred.');
    });

    it('bar widths are relative to the largest value; donut is clamped to 0-100', function () {
      var vm = $controller('HomeController', { $scope: $rootScope.$new() });
      var list = [{ value: 4 }, { value: 2 }];

      expect(vm.relative(4, list)).toBe(100);
      expect(vm.relative(2, list)).toBe(50);
      expect(vm.relative(1, [])).toBe(0);
      expect(vm.donut(150).background).toContain('100%');
      expect(vm.donut(-5).background).toContain('0%');
    });
  });

  describe('SearchController', function () {
    beforeEach(function () { TestUtils.loginAs('Teacher', 'Meena'); });

    it('searches the API for the q in the URL and groups the hits by type', function () {
      $location.search('q', 'asha');
      $httpBackend.expectGET(API + '/search?q=asha').respond([
        { type: 'Student', id: 7, title: 'Asha Kumar', subtitle: 'REG2301 - CSE' },
        { type: 'Teacher', id: 3, title: 'Asha Rao', subtitle: 'EMP9 - Maths' }
      ]);

      var vm = $controller('SearchController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.searched).toBe(true);
      expect(vm.groups.Student.length).toBe(1);
      expect(vm.groups.Teacher.length).toBe(1);
      expect(vm.groups.Subject.length).toBe(0);
    });

    it('does not call the API for a term shorter than 2 characters', function () {
      $location.search('q', 'a');
      var vm = $controller('SearchController', { $scope: $rootScope.$new() });

      expect(vm.tooShort).toBe(true);
      expect(vm.results).toEqual([]);
    });

    it('shows "no results" for an empty answer', function () {
      $location.search('q', 'zzzz');
      $httpBackend.expectGET(API + '/search?q=zzzz').respond([]);

      var scope = $rootScope.$new();
      scope.vm = $controller('SearchController', { $scope: scope });
      $httpBackend.flush();

      var dom = $compile('<div>' + TestUtils.loadTemplate('search.html') + '</div>')(scope);
      scope.$digest();
      expect(dom[0].querySelector('#search-empty')).not.toBeNull();
    });

    it('shows an error message when the search fails', function () {
      $location.search('q', 'asha');
      $httpBackend.expectGET(API + '/search?q=asha').respond(500, { message: 'A database error occurred.' });

      var vm = $controller('SearchController', { $scope: $rootScope.$new() });
      $httpBackend.flush();

      expect(vm.error).toBe('A database error occurred.');
    });

    it('builds links to the profile pages and the filtered subject list', function () {
      var vm = $controller('SearchController', { $scope: $rootScope.$new() });

      expect(vm.link({ type: 'Student', id: 7 })).toBe('#!/students/7');
      expect(vm.link({ type: 'Teacher', id: 3 })).toBe('#!/teachers/3');
      expect(vm.link({ type: 'Subject', id: 1, title: 'Data Structures' })).toBe('#!/subjects?q=Data%20Structures');
    });

    it('submit() puts the trimmed term in the URL', function () {
      var vm = $controller('SearchController', { $scope: $rootScope.$new() });
      vm.query = '  ravi ';
      vm.submit();

      expect($location.search().q).toBe('ravi');
    });
  });

  describe('NavController', function () {
    it('header search goes to /search?q=...', function () {
      var vm = $controller('NavController', { $scope: $rootScope.$new() });
      vm.term = ' divya ';
      vm.search();

      expect($location.path()).toBe('/search');
      expect($location.search().q).toBe('divya');
    });

    it('ignores an empty search term', function () {
      $location.path('/home');
      var vm = $controller('NavController', { $scope: $rootScope.$new() });
      vm.term = '   ';
      vm.search();

      expect($location.path()).toBe('/home');
    });

    it('reports the logged-in role and logs out', function () {
      TestUtils.loginAs('Teacher', 'Meena');
      var vm = $controller('NavController', { $scope: $rootScope.$new() });

      expect(vm.isLoggedIn()).toBe(true);
      expect(vm.role()).toBe('Teacher');

      vm.logout();
      expect(vm.isLoggedIn()).toBe(false);
      expect($location.path()).toBe('/login');
    });
  });
});
