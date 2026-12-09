import { reactive } from '../app.js';
//import { PageViewModelInstanceAbstract } from './PageViewModelInstanceAbstract_v5.js';
import { CTX_BL_CompResult } from '../pro-trans-core/v5/bl-extensions/comp-result-api.js';

export class StandardComputaionsPageApp extends PageViewModelInstanceAbstract {
    constructor(httpClient, compCtx) {
        super({
            pageCode: 'std-computations-new',
            pageName: 'Стандартный расчёт СТ',
            pageDescription: '',
            htmlTemplate: null,
        }, {
            data() {
                return {
                    //compCtx: reactive(ProTransCompCtx),
                    compCtx: reactive(ProTransCompCtx_v5),
                    //compCtx_v5: reactive(ProTransCompCtx_v5),
                    stdCompCtx: {
                        instance: compCtx,
                        params: {}
                    },
                    options: [
                        { text: 'Al', value: 'Al' },
                        { text: 'Cu', value: 'Cu' },
                    ],
                    allowedSchemes: [
                        { text: 'Y', value: 'Y' },
                        { text: 'D', value: 'D' },
                    ],
                }
            },
            watch: {
                //!? срабатывает при любом изменении соотв. свойства из объекта data, на любом уровне вложения

                //#region canvas_table watchers
                'compCtx.MW.diameterOfCircumscribedCircle': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                'compCtx.MW.stepsQuantity': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                'compCtx.MW.channelWidth': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                'compCtx.MW.numberOfPacketWithChannel': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                'compCtx.MW.packetsQuantity': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                    //for (i = 0; i < el_delta.length; i++) {
                    //    console.log(el_delta[i]);
                    //}
                },
                'compCtx.MW.lastPacketWidth': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                'compCtx.MW.steelMark': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                'compCtx.MW.steelMark': function (newValue, oldvalue) {
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                //#endregion canvas_table watchers
            },
            methods: {
                endWorkToCrmRequest() {
                    this.compCtx.CDS.idCrmRequest = null;
                    this.compCtx.CDS.nameCrmRequest = null;
                    this.compCtx.CDS.idCompResult = null;
                    this.compCtx.CDS.nameTransformer = null;
                    this.compCtx.CDS.numberCompSheet = null;
                    this.compCtx.CDS.crmRequest = null;
                    var hendlerHtml = document.getElementById(`hendlerHtml`);
                    if (hendlerHtml != null) {
                        hendlerHtml.textContent = "";
                    }
                },

                testPropBlock() {
                    //console.log("test_V5");
                    //console.log("test BD = ", this.compCtx_v5.BD.testProp(this.compCtx.BD));
                    //console.log("test lvw CMP", this.compCtx_v5.LVW.testProp(this.compCtx.LVW));
                    //console.log("test lvw UIP", this.compCtx_v5.LVW.testProp(this.compCtx.LVW));
                    //console.log("test hvw CMP", this.compCtx_v5.HVW.testProp(this.compCtx.HVW));
                    //console.log("test hvw UIP", this.compCtx_v5.HVW.testProp(this.compCtx.HVW));
                    //console.log("test RS = ", this.compCtx_v5.testProp(this.compCtx_v5.RS, this.compCtx.RS));
                    //console.log("test IC = ", this.compCtx_v5.testProp(this.compCtx_v5.IC, this.compCtx.IC));
                    //console.log("test SCP = ", this.compCtx_v5.testProp(this.compCtx_v5.SCP, this.compCtx.SCP));
                    //console.log("test TMP = ", this.compCtx_v5.testProp(this.compCtx_v5.TMP, this.compCtx.TMP));
                    //console.log("test SteelPackets = ", this.compCtx_v5.MW.testPropSteelPackets(this.compCtx.MW.SteelPackets));
                    //console.log("test MW = ", this.compCtx_v5.testProp(this.compCtx_v5.MW, this.compCtx.MW));
                    //console.log("test CI = ", this.compCtx_v5.testProp(this.compCtx_v5.CI, this.compCtx.CI));
                },
                //#region PDF PRINTING AND VIEW
                openPrintPage_writeDocumentInNewTab(viewHtml) {
                    var tab = window.open('about:blank', '_blank');
                    tab.document.write(viewHtml); // where 'html' is a variable containing your HTML
                    tab.document.close(); // to finish loading the page
                },
                async openPrintPage() {
                    var compResult = CTX_BL_CompResult.createCompResult2(this.compCtx);
                    compResult["ParamsInfoPool"] = {};
                    [
                        'CDS_CMP',
                        'LVW_CMP',
                        'HVW_CMP',
                        'CI_CMP',
                        'SCP_CMP',
                        'RS_CMP',
                        'MWCD_CMP',
                        'MWASI_CMP',
                        'MWPA_CMP',
                        'MEV_CMP',
                        'CMN_UIP',
                        'CDS_UIP',
                        'BID_UIP',
                        'LVW_UIP',
                        'HVW_UIP',
                        'RS_UIP',
                        'MWCD_UIP',
                    ].forEach((poolPrefix) => {
                        this.compCtx.getKeysContains(poolPrefix).forEach((poolId) => {
                            var paramInfoPool = this.compCtx._parametersInfoPool.get(poolId);
                            compResult["ParamsInfoPool"][poolId] = {
                                DesignName: paramInfoPool.designName,
                                CompSheetName: paramInfoPool.compSheetName,
                                MeasurementUnit: paramInfoPool.measurementUnit,
                            };
                        });
                    });
                    var printViewHtml = await httpClient.OUT_DOCS.getCompDataSheetPrintView(compResult);
                    this.openPrintPage_writeDocumentInNewTab(printViewHtml);
                },
                //#endregion PDF PRINTING AND VIEW

                async getWord() {
                    var compResult = CTX_BL_CompResult.createCompResult2(this.compCtx);
                    await httpClient.OUT_DOCS.getCompDataSheetWord(compResult);
                },
                async getDefaultExcel() {
                    var blob = await httpClient.OUT_DOCS.getDefaultExcel();
                    httpClient.OUT_DOCS.downloadApiDocument(blob, "Базовый расчет.xlsm");
                },

                async updateThisCompResult() {
                    try {
                        var compResult = CTX_BL_CompResult.createCompResult2(this.compCtx);
                        var respounse = await HTTP_CLIENT.COMP_RESULT.update(compResult);
                        console.log(respounse);
                        console.log(compResult);
                        ToastrMsgService.trigger_Success('Расчет обновлен!', respounse);
                    } catch (e) { ToastrMsgService.trigger_Err('Ошибка!', e.message); }
                },

                //#region Optimal MW
                searchBestOptionMW() {
                    var SteelPackets = this.compCtx.MW.SteelPackets;
                    this.compCtx.OptimalMW.listOptimalMW = [];
                    this.compCtx.OptimalMW.minInductionOptions = [];
                    var maxCoil = this.compCtx.MW.acceptedPacketsWidts.indexOf(SteelPackets[0]._widthRecommended) - 1;
                    var minCoil = maxCoil - 3;
                    this.compCtx.OptimalMW.isOptimalMWcalc = true;
                    var lenResult = 4;
                    const start = performance.now();
                    this.chekStarCalc("optimalMW", this.compCtx.OptimalMW.isOptimalMWcalc, this.compCtx.OptimalMW.listWidthTwoPaket);

                    //
                    const optimalCompMgmt = new OptimalCompWorkersManagement_Magnet();
                    optimalCompMgmt.initWorkers(minCoil, maxCoil);
                    var base = this;
                    var errorHandler = function (e) {
                        console.log("error", e);
                        base.compCtx.OptimalMW.isOptimalMWcalc = true;
                        base.chekStarCalc("optimalMW", base.compCtx.OptimalMW.isOptimalMWcalc, base.compCtx.OptimalMW.listWidthTwoPaket);
                        optimalCompMgmt.destroyWorkers();
                        ToastrMsgService.trigger_Err('Ошибка in worker!', e.message);
                    };
                    var handler = function (e) {
                        if (e.data.type == "finish") {
                            base.compCtx.OptimalMW.listOptimalMW.push(e.data.result);
                            base.compCtx.OptimalMW.minInductionOptions.push(e.data.minInduction);
                            var end = performance.now();
                            var time = end - start;

                            //base.stepProgBar(0);
                            console.log('Время выполнения = ' + time);
                            if (base.compCtx.OptimalMW.listOptimalMW.length == lenResult) {
                                base.compCtx.OptimalMW.isOptimalMWcalc = false;
                                if (base.compCtx.OptimalMW.minInductionOption == null) {
                                    base.compCtx.MW.BL.CMP_OPS_AllSteelPacketsTable();
                                    ToastrMsgService.trigger_Err(`Не возможно достичь индукции ${base.compCtx.MW.CMP.inductionPreliminary}
                                        при данном сочетании параметров.`);
                                }
                                else {
                                    base.activOtimalOptionsMW();
                                    ToastrMsgService.trigger_Success('Оптимальные расчеты подобраны!');
                                }
                                //base.compCtx.OptimalTrans.listOptimalTrans.sort(function (a, b) {
                                //    return a.coilsQuantity - b.coilsQuantity;
                                //});
                                setTimeout(() => {
                                    base.chekStarCalc("optimalMW", base.compCtx.OptimalMW.isOptimalMWcalc, base.compCtx.OptimalMW.listWidthTwoPaket);
                                    optimalCompMgmt.destroyWorkers();
                                }, 500);
                            }
                        }
                        if (e.data.type == "step") {
                            base.stepProgBar(e.data.result, e.data.workerId, lenResult, "optimalMW")
                        }
                        if (e.data.type == "error") {
                            console.log(`error in ${e.data.workerId}`, e.data.result);
                            lenResult -= 1;

                            optimalCompMgmt.destroyWorker(e.data.workerId);
                            ToastrMsgService.trigger_Err('Ошибка in worker!', e.data.result);
                        }
                    };

                    optimalCompMgmt.registerOnMessageHandlers(handler);
                    optimalCompMgmt.registerOnErrorHandlers(errorHandler);
                    var dirs = {
                        DIR_ImbaseInfoDto: this.compCtx.DIR_ImbaseInfoDto,
                        DIR_EndInsulationDMD: this.compCtx.DIR_EndInsulationDMD,
                        DIR_Plate: this.compCtx.DIR_Plate,
                        DIR_CoilSection: this.compCtx.DIR_CoilSection,
                        DIR_PrisePool: this.compCtx.DIR_PrisePool,
                        DIR_MakingFrames: this.compCtx.DIR_MakingFrames,
                        DIR_Rig: this.compCtx.DIR_Rig,
                        DIR_Foil: this.compCtx.DIR_Foil,
                        DIR_WindingMaterials: this.compCtx.DIR_WindingMaterials,
                        DIR_Insulations: this.compCtx.DIR_Insulations,
                        DIR_SchemeAndConnGroups: this.compCtx.DIR_SchemeAndConnGroups,
                        DIR_steelTableParams: this.compCtx.unknowns,
                        electricParams: this.compCtx.DIRS.STEEL.electricParams,
                        marks: this.compCtx.DIRS.STEEL.marks,
                    };
                    dirs = JSON.parse(JSON.stringify(dirs));
                    for (var i = minCoil; i <= maxCoil; i++) {
                        var width = this.compCtx.MW.acceptedPacketsWidts[i];
                        this.compCtx.MW.SteelPackets[1]._widthRecommended = width;
                        this.compCtx.MW.BL.compHandlers.onPacketWidthRecommendedChanged();
                        var compResult = CTX_BL_CompResult.createCompResult2(this.compCtx);
                        compResult = JSON.parse(JSON.stringify(compResult));
                        optimalCompMgmt.startOptimalComputing(i, dirs, compResult);
                    }
                },
                activOtimalOptionsMW() {
                    var OptimalMW = this.compCtx.OptimalMW;
                    var MW = this.compCtx.MW;
                    for (var i = 0; i < MW.packetsQuantity; i++) {
                        MW.SteelPackets[i]._widthRecommended = OptimalMW.optimalOptions.SteelPackets[i].widthRecommended;
                    }
                    MW.BL.compHandlers.onPacketWidthRecommendedChanged();
                    this.canvas_table_update();
                    this.update_delta_status();
                    var myButton = document.getElementById('isVisMinInduction');
                    myButton.style.visibility = 'visible';
                    ToastrMsgService.trigger_Success(`Оптимальные параметры подобраны!
                                        Минимальная возможная индукция ${this.compCtx.OptimalMW.minInductionOption.induction}`);
                },
                activMinInductionMW() {
                    var myButton = document.getElementById('isVisMinInduction');
                    myButton.style.visibility = 'hidden';
                    //

                    var OptimalMW = this.compCtx.OptimalMW;
                    var MW = this.compCtx.MW;
                    if (MW.packetsQuantity == OptimalMW.minInductionOption.SteelPackets.length) {
                        for (var i = 0; i < MW.packetsQuantity; i++) {
                            MW.SteelPackets[i]._widthRecommended = OptimalMW.minInductionOption.SteelPackets[i].widthRecommended;
                        }
                        MW.BL.compHandlers.onPacketWidthRecommendedChanged();
                        this.canvas_table_update();
                        this.update_delta_status();

                        ToastrMsgService.trigger_Success(`Построен магнит с минимальной индукцией
                                                     ${this.compCtx.OptimalMW.minInductionOption.induction}`);
                    }
                    if (this.compCtx.OptimalMW.minInductionOption.induction != this.compCtx.MW.CMP.I) {
                        ToastrMsgService.trigger_Err(`Праметры магнитопровода были изменнены,
                                                    пресчитайте оптимальный значения.`);
                    }
                },
                getFullSteps() {
                    var result = 0;
                    for (var i = 1; i <= this.compCtx.MW.packetsQuantity - 2; i++) {
                        result += Math.pow(this.compCtx.OptimalMW.scopeAction, i);
                    }
                    return result;
                },
                //#endregion Optimal MW

                //#region Progress Bar серия
                stepProgBar(step, id, lenResult, lable) {
                    var progBar = document.getElementById(`progress-bar-${lable}_${id}`);
                    if (progBar != null) {
                        var fullstep = this.getFullSteps() * lenResult;
                        var progres = (step / fullstep) * 100;
                        var progresFull = progres;
                        progres = Math.ceil(progres * 6);
                        progBar.style.width = `${progresFull}%`;
                        progBar.ariaValueNow = progres;
                    }
                },
                chekStarCalc(lable, hasStarted, listProg) {
                    var buttom = document.getElementById(`button_${lable}`);
                    var el = document.getElementById(`loadingCalc_${lable}`);
                    var progBars = document.getElementById(`progress-bar-${lable}-div`);
                    if (buttom != null && el != null && progBars != null) {
                        if (hasStarted) {
                            buttom.disabled = true;
                            el.classList.add("spinner-border");
                            progBars.style.visibility = 'visible';
                        } else {
                            el.classList.remove("spinner-border");
                            this.progBar_Clear(listProg, lable);
                            progBars.style.visibility = 'hidden';
                            buttom.disabled = false;
                        }
                    }
                },
                progBar_Clear(listProg, lable) {
                    for (var i = 0; i < listProg.length; i++) {
                        var id = listProg[i].id;
                        var progBar = document.getElementById(`progress-bar-${lable}_${id}`);
                        if (progBar != null) {
                            progBar.style.width = `0%`;
                            progBar.ariaValueNow = 0;
                            progBar.innerText = ``;
                        }
                    }
                },
                //#endregion Progress Bar серия

                validate: function (e) {
                    let char = String.fromCharCode(e.keyCode); // Get the character
                    if (/^[^e]+$/.test(char)) return true; // Match with regex
                    else e.preventDefault(); // If not match, don't add to input text
                },

                async saveCompResult() {
                    try {
                        var compResult = CTX_BL_CompResult.createCompResult2(this.compCtx);
                        console.log("user", await httpClient.IDENTITY.domainSignInProTrans());
                        compResult.Creator = (await httpClient.IDENTITY.domainSignInProTrans()).userName;
                        var response = await httpClient.COMP_RESULT.add(compResult);
                        console.log(response);
                        //console.log("json", JSON.stringify(compResult));
                        ToastrMsgService.trigger_Success('Расчёт сохранён!', response);
                    } catch (e) { ToastrMsgService.trigger_Err('Ошибка!', e.message); }
                },
                async addToSeries() {
                    try {
                        var compResult = CTX_BL_CompResult.createCompResult2(this.compCtx);
                        compResult.Creator = (await httpClient.IDENTITY.domainSignInProTrans()).userName;
                        var response = await httpClient.SERIES.addTransformerToSeries(compResult);
                        console.log(response);
                        console.log(compResult);
                        ToastrMsgService.trigger_Success('Расчёт добавлен в серию!', response);
                    } catch (e) {
                        console.log(e.message);
                    }
                },

                export2Word(element) {
                    var html, link, blob, url, css;

                    css = (
                        '<style>' +
                        '@page WordSection1{size: 841.95pt 595.35pt;mso-page-orientation: landscape;}' +
                        'div.WordSection1 {page: WordSection1;}' +
                        '</style>'
                    );

                    //html = element.innerHTML;
                    html = element;
                    blob = new Blob(['\ufeff', css + html], {
                        type: 'application/msdoc'
                    });
                    url = URL.createObjectURL(blob);
                    link = document.createElement('A');
                    link.href = url;
                    link.download = 'Document';  // default name without extension
                    document.body.appendChild(link);
                    if (navigator.msSaveOrOpenBlob) navigator.msSaveOrOpenBlob(blob, 'Document.doc'); // IE10-11
                    else link.click();  // other browsers
                    document.body.removeChild(link);
                },
                packetThicknessChanged() {
                    this.compCtx.MW.BL.compHandlers.onPacketThicknessUserChanged();
                    this.canvas_table_update();
                    this.update_delta_status();
                },
                canvas_table_update() {
                    var el = document.getElementById("canvasTable");
                    if (el != null) {
                        var listPacketsSet = this.compCtx.MW._packets;
                        var diameter = this.compCtx.MW.diameterOfCircumscribedCircle;
                        var channelWidth = (this.compCtx.MW.channelWidth * this.compCtx.MW.numberOfPacketWithChannel) / 2;
                        var NumberOfPacketWithChannel = this.compCtx.MW.numberOfPacketWithChannel;
                        var widthCanvasHolst = (diameter / 2 + 80) * 1.7;
                        el.width = widthCanvasHolst;
                        el.height = widthCanvasHolst;
                        draw(el, listPacketsSet, diameter, channelWidth, NumberOfPacketWithChannel);
                    }
                },
                checking_delta_range(html_el, listPacketsSet) {
                    var len = Math.min(html_el.length, listPacketsSet.length);
                    for (var i = 0; i < len; i++) {
                        html_el[i].classList.remove("alert-problem", "alert-good");
                        if (listPacketsSet[i].correctionDelta >= 3 || listPacketsSet[i].correctionDelta <= -3) {
                            html_el[i].classList.add("alert-problem");
                        }
                        else {
                            html_el[i].classList.add("alert-good");
                        }
                    }
                },
                update_delta_status() {
                    var listPacketsSet = this.compCtx.MW._packets;
                    var el_delta = document.getElementsByClassName("delta");
                    this.checking_delta_range(el_delta, listPacketsSet);
                },
                packetWidthRecommendedChanged() {
                    console.log(this.compCtx);
                    this.compCtx.MW.BL.compHandlers.onPacketWidthRecommendedChanged();
                    this.canvas_table_update();
                    this.update_delta_status();
                }
            },
            computed: {
                shortSpecificLosessInductionHole() {
                    ;
                    return this.compCtx.CI.specificLosessInductionHole.toFixed(4);
                },
                shortFullMagPowerInductionHole() {
                    return this.compCtx.CI.fullMagPowerInductionHole.toFixed(4);
                },
                shortSpecificLosessInductionMain() {
                    return this.compCtx.CI.specificLosessInductionMain.toFixed(4);
                },
                shortCoilSectionLVW() {
                    return this.compCtx.LVW.coilSection.toFixed(2);
                },
                shortCoilSectionHVW() {
                    return this.compCtx.HVW.coilSection.toFixed(2);
                },
                shortFullMagPowerInductionMain() {
                    return this.compCtx.CI.fullMagPowerInductionMain.toFixed(4);
                }
            },
            created() {
                //!? инициализация всех параметров в контексте приложения
                for (var [poolId, param] of this.stdCompCtx.instance.parametersInfoPool.entries()) {
                    this.stdCompCtx.params[poolId] = {
                        designName: param.designName,
                        measurementUnit: param.measurementUnit,
                        compSheetName: param.compSheetName,
                        currentValue: this.stdCompCtx.instance.getParamValue(poolId)
                    }
                }
                //? переместить в слушатели расширения
                //!? Так слушаем события контекста расчёта, которые он отправляет после вычислений в шину событий JS
                window.addEventListener(EVENTS_ROUTES.comp_params_changed, (e) => {
                    //!? обработчик входного объекта, проходит по его свойствам
                    //!? и пробрасывает полученные значения в свойства приложения сбинденые к UI
                    for (const [propName, value] of Object.entries(e.detail.paramsChangedData)) {
                        try {
                            this.stdCompCtx.params[propName].currentValue = value;
                        } catch (e) {
                            console.warn(propName, value);
                            console.log(e);
                            throw e;
                        }
                    }
                });
            },
            async mounted() {
                //this.requestCrmInWork();
                //var test = await getImbase();
                this.chekStarCalc("optimalMW", this.compCtx.OptimalMW.isOptimalMWcalc, this.compCtx.OptimalMW.listWidthTwoPaket);
                this.canvas_table_update();
                this.update_delta_status();
                this.testPropBlock();
            },
            unmounted() { }
        });
        if (this.htmlTemplate == null) {
            httpClient.PAGES.getPageHtml(this.pageCode).then(html => {
                this.htmlTemplate = html;
            });
        }
    }
}