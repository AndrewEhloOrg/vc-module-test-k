angular.module('AndrewEhloOrg.TestK')
    .factory('AndrewEhloOrg.TestK.webApi', ['$resource', function ($resource) {
        return $resource('api/test-k');
    }]);
