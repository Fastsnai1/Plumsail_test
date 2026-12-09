export const { createApp, reactive, ref } = Vue;
const partialAppContainderId = 'patial-page-container';
import { StandardComputaionsPageApp } from './page-view-apps/std-computations-new.js';
import { StartPartialPageApp } from './page-view-apps/page-app.start-partial-page.js';
import { ComputationResultsPageApp } from './page-view-apps/page-app.comp-result.js';
import { DirCoefficientsPageApp } from './page-view-apps/page-app.dir-coefficients.js';
import { CrmRequestsPageApp } from './page-view-apps/page-app.crm-requests.js';
import { DirParamsPageApp } from './page-view-apps/page-app.dir-params.js';
import { OptimalCompResultPageApp } from './page-view-apps/page-app.optimal-comp-result.js';
import { SelectTypeCompPageApp } from './page-view-apps/page-app.select-type-comp.js';

//!? Настраиваем библиотеку toastr
toastr.options = {
    "closeButton": true,
    "debug": false,
    "progressBar": true,
    "positionClass": "toast-bottom-left",
    "preventDuplicates": false,
    "onclick": null,
    "showDuration": "300",
    "hideDuration": "1000",
    "timeOut": "15000",
    "extendedTimeOut": "3000",
    "showEasing": "swing",
    "hideEasing": "linear",
    "showMethod": "fadeIn",
    "hideMethod": "fadeOut"
};

const app_new_data = {
    data() {
        return {
            session: {
                loggedUserName: 'Anonymous',
                leftMenuContent: {
                    mainMenuGroups: [{
                        mainGroupName: 'Главное меню',
                        subGroups: [
                            {
                                subGroupCssClass: 'pe-7s-plugin',
                                subGroupName: 'Общее',
                                menuItems: [
                                    {
                                        menuItemName: 'Стартовая страница',
                                        pageCode: 'start-page'
                                    }
                                ]
                            }, {
                                subGroupCssClass: 'pe-7s-plugin',
                                subGroupName: 'Расчёт',
                                menuItems: [
                                    {
                                        menuItemName: 'Расчет',
                                        pageCode: 'std-computations-new'
                                    }, {
                                        menuItemName: 'Сохраненные расчеты',
                                        pageCode: 'comp-results'
                                    }, {
                                        menuItemName: 'Оптимальный расчет',
                                        pageCode: 'optimal-comp-results'
                                    }, {
                                        menuItemName: 'Выбор типа расчёта',
                                        pageCode: 'select-type-computations'
                                    }
                                ]
                            }, {
                                subGroupCssClass: 'pe-7s-plugin',
                                subGroupName: 'Заявки на расчёт',
                                menuItems: [
                                    {
                                        menuItemName: 'Журнал заявок',
                                        pageCode: 'crm-requests'
                                    }
                                ]
                            }, {
                                subGroupCssClass: 'pe-7s-plugin',
                                subGroupName: 'Справочная информация',
                                menuItems: [
                                    {
                                        menuItemName: 'Справочник коэффициентов',
                                        pageCode: 'dir-coefficients'
                                    }, {
                                        menuItemName: 'Справочник параметров',
                                        pageCode: 'dir-params'
                                    },
                                ]
                            }
                        ]
                    }]
                },
                datePicker: {
                    settings: {
                        locale: {
                            format: 'DD.MM.YY',
                            separator: ' - ',
                            applyLabel: 'ОК',
                            cancelLabel: 'Отмена',
                            fromLabel: 'From',
                            toLabel: 'To',
                            customRangeLabel: 'Выбор диапазона',
                            weekLabel: 'H',
                            daysOfWeek: [
                                'Пн',
                                'Вт',
                                'Ср',
                                'Чт',
                                'Пт',
                                'Сб',
                                'Вс'
                            ],
                            monthNames: [
                                'Январь',
                                'Февраль',
                                'Март',
                                'Апрель',
                                'Май',
                                'Июнь',
                                'Июль',
                                'Август',
                                'Сентябрь',
                                'Октябрь',
                                'Ноябрь',
                                'Декабрь'
                            ],
                            firstDay: 1
                        },
                        ranges: {
                            'Сегодня': [moment().startOf('day'), moment()],
                            'Вчера': [moment().subtract(1, 'days').startOf('day'), moment().subtract(1, 'days').endOf('day')],
                            '7 дней': [moment().subtract(6, 'days').startOf('day'), moment()],
                            '30 дней': [moment().subtract(29, 'days').startOf('day'), moment()],
                            'Этот месяц': [moment().startOf('month'), moment().endOf('month')],
                            'Прошлый месяц': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')],
                        },

                        //timePicker: true,
                        //timePicker24Hour: true,
                        //timePickerIncrement: 1,
                    },
                    isInitialized: false
                },
                pageSelectionHandlingInProgress: false,
                selectedMenuItem: null,
                pages: new Map(),
                currentPageModel: new StartPartialPageApp(HTTP_CLIENT.PAGES),
            },
        }
    },
    methods: {
        // определяет что вызываемое представление выбрано в текущий момент
        theSameMenuItemSelected(pageCode) {
            if (this.session.selectedMenuItem != null && this.session.selectedMenuItem.pageCode == pageCode) {
                return true;
            }
            else {
                return false;
            }
        },
        session_onMenuItemSelected(menuItem) {
            if (this.session.pageSelectionHandlingInProgress) { return; }
            if (this.theSameMenuItemSelected(menuItem.pageCode)) { return; }

            this.session.pageSelectionProgress = true;

            //!? Шаг 1: устанавливаем выбранный пункт меню в соотв. поле сессии
            this.session.selectedMenuItem = menuItem;

            if (this.session.currentPageModel && this.session.currentPageModel.isMounted) {
                this.session.currentPageModel.unmountVueInstance();
            }

            this.session.currentPageModel = this.session.pages.get(menuItem.pageCode);

            if (this.session.currentPageModel == null) {
                this.session.pageSelectionProgress = false;
                throw new Error('Страница [' + menuItem.pageCode + '] не найдена!');
            }

            document.getElementById(partialAppContainderId).innerHTML = this.session.currentPageModel.htmlTemplate;
            this.session.currentPageModel.mountVueInstance('#' + partialAppContainderId);
            this.session.pageSelectionProgress = false;
        },
    },
    created() {
        //!? тут заполняем пул экземплярами страниц
        this.session.pages.set('start-page', new StartPartialPageApp(HTTP_CLIENT.PAGES));
        this.session.pages.set('static-template-example-page', new StaticHtmlTemplate_PartialPageApp());
        this.session.pages.set('server-template-example-page', new ServerHtmlTemplate_PartialPageApp(HTTP_CLIENT.PAGES));
        this.session.pages.set('std-computations-new', new StandardComputaionsPageApp(HTTP_CLIENT, ProTransCompCtx_v5));
        this.session.pages.set('comp-results', new ComputationResultsPageApp(HTTP_CLIENT.PAGES));
        this.session.pages.set('select-type-computations', new SelectTypeCompPageApp(HTTP_CLIENT.PAGES));
        this.session.pages.set('crm-requests', new CrmRequestsPageApp(HTTP_CLIENT));
        this.session.pages.set('dir-coefficients', new DirCoefficientsPageApp(HTTP_CLIENT.PAGES, ProTransCompCtx_v5));
        this.session.pages.set('dir-params', new DirParamsPageApp(HTTP_CLIENT.PAGES, ProTransCompCtx_v5));
        this.session.pages.set('optimal-comp-results', new OptimalCompResultPageApp(HTTP_CLIENT.PAGES, ProTransCompCtx_v5));
    },
    beforeMount() {
        //console.log('beforeMount', this.session.leftMenuContent.mainMenuGroups[0].subGroups[0].menuItems[0]);
        //var firstPageMenuItem = this.session.leftMenuContent.mainMenuGroups[0].subGroups[0].menuItems[0]
    },
    mounted() {
        this.session_onMenuItemSelected({
            pageCode: 'start-page',
            menuItemName: 'Стартовая страница'
        });
        HTTP_CLIENT.IDENTITY.domainSignInProTrans().then(r => {
            this.session.loggedUserName = r.userName;
        });
    }
}
export const app_new_instance = createApp(app_new_data);
app_new_instance.component('button-test', {
    data() {
        return { count: 0 }
    },
    template: `
    <button @click="count++">
      Счётчик кликов — {{ count }}
    </button>`
});

app_new_instance.config.globalProperties.$appName = 'СВЭЛ ProTrans UI';

//TODO: переместить в методы основного приложения
COMP_CTX_EVENTS_SVC.listener.onPramComputaionErrorRaised(function (paramContext) {
    ToastrMsgService.trigger_Err('Ошибка вычисления параметра!',
        `В логике расчета параметра [${paramContext.handledParamId}] возникла ошибка! DBG_STR: ${paramContext.message}`);
    console.log(paramContext);
});