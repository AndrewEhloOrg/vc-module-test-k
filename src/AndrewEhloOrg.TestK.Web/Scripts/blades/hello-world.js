angular.module('AndrewEhloOrg.TestK')
    .controller('AndrewEhloOrg.TestK.helloWorldController', ['$scope', 'AndrewEhloOrg.TestK.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestK';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestK.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
