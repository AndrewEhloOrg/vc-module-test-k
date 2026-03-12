// Call this to register your module to main application
var moduleName = 'AndrewEhloOrg.TestK';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestKState', {
                    url: '/test-k',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'AndrewEhloOrg.TestK.helloWorldController',
                                template: 'Modules/$(AndrewEhloOrg.TestK)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-k',
                icon: 'fa fa-cube',
                title: 'TestK',
                priority: 100,
                action: function () { $state.go('workspace.TestKState'); },
                permission: 'test-k:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
