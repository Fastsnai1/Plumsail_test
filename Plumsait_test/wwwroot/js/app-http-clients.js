"use strict"

const getFetchResponse = async (addr, settings, displayErrorModal = false) => {
    try {
        var response = await fetch(addr, settings);
        if (!response.ok) {
            console.log(await response.json());
            throw new Error(response.statusText);
        }
        return await response.json();
    } catch (error) {
        console.error("Error:", error);
        if (displayErrorModal) {
            Swal.fire({
                icon: "error",
                title: "Ошибка выполнения!",
                html: `<p><b>ERROR:</b> ${error.message}</p>`,
            });
        }
        throw error;
    }
}
const getImbase = async (addr, settings, displayErrorModal = false) => {
    var requestSettings = {
        method: "GET",
        credentials: 'include',
        headers: { "Content-Type": "text/plain" }
    };
    try {
        var response = await fetch(
            "http://57-reports-1:2000/svel-intgr-api/v1/xml-storage/items-info/imbase-info-data?imbaseTableCode=20600308 ",
            requestSettings);
        if (!response.ok) {
            console.log(await response.json());
            throw new Error(response.statusText);
        }
        return await response.json();
    } catch (error) {
        console.error("Error:", error);
        if (displayErrorModal) {
            Swal.fire({
                icon: "error",
                title: "Ошибка выполнения!",
                html: `<p><b>ERROR:</b> ${error.message}</p>`,
            });
        }
        throw error;
    }
}

const HTTP_CLIENT = {
    getFetchResponse: async (addr, settings, displayErrorModal = false) => {
        try {
            var response = await fetch(addr, settings);
            if (!response.ok) {
                var massageRespose = await response.json();
                console.log("massage: ", massageRespose);
                throw new Error(massageRespose);
            }
            return await response.json();
        } catch (error) {
            console.error("Error:", error);
            if (displayErrorModal) {
                Swal.fire({
                    icon: "error",
                    title: "Ошибка выполнения!",
                    html: `<p><b>ERROR:</b> ${error.message}</p>`,
                });
            }
            throw error;
        }
    },

    IDENTITY: {
        baseUsersAndRoles: apiResources.UsersAndRoles,
        baseNtlmAddr: apiResources.IdentityNtlm,
        domainSignInProTrans: async function () {
            var response2 = await fetch(this.baseNtlmAddr + '/user-sign-in', {
                credentials: 'include'
            });
            var user = await response2.json();
            window.correntUser = user;
            return user;
        },
        getSystemUsers: async function () {
            var response2 = await fetch(this.baseUsersAndRoles + '/system-users', {
                credentials: 'include'
            });
            var user = await response2.json();
            return user;
        },
        getUsersInRole: async function (role) {
            var response2 = await fetch(this.baseUsersAndRoles + `/system-users-in-role?role=${role}`, {
                credentials: 'include'
            });
            var user = await response2.json();
            return user;
        }
    },
};