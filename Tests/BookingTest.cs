using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using MagnoliaTest.Pages;
using MagnoliaTest.Utilities;
using MagnoliaTest.Utilities;

namespace MagnoliaTest.Tests
{
    [TestFixture, Order(6), NonParallelizable]
    public class BookingTest : BaseTest
    {
        [Test, Order(1)]
        public void VerifyProperties()
        {
            var nav = new NavigationPage(driver);
            nav.NavigateToSubPage("TOURS", "Active");

            var tour = new TourPage(driver);
            tour.OpenTour("Hut to Hut in the Swiss Alps");

            tour.VerifyTourProperties(
                expectedStartCity: TestData.GetString("TourCheck.ExpectedStartCity"),
                expectedDuration: TestData.GetString("TourCheck.ExpectedDuration"),
                expectedTourOperator: TestData.GetString("TourCheck.ExpectedTourOperator")
            );
        }

        [Test, Order(2)]
        public void Booking()
        {
            var nav = new NavigationPage(driver);
            nav.NavigateToSubPage("TOURS", "Active");

            var tour = new TourPage(driver);
            tour.OpenTour("Hut to Hut in the Swiss Alps");
            tour.BookTour();

            var booking = new BookingPage(driver);

            // Step 1
            booking.Step1_PassangersAndUpgrades(
                adults: ((int)TestData.Booking.AdultNumber).ToString(),
                youth: ((int)TestData.Booking.YouthNumber).ToString(),
                upgradePickup: (bool)TestData.Booking.UpgradePickup,
                upgradeCo2: (bool)TestData.Booking.UpgradeCo2,
                upgradeSupport: (bool)TestData.Booking.UpgradeSupport,
                mealYesNoValue: TestData.Booking.Meal.ToString()
            );

            // Step 2
            booking.Step2_MealOptionsAndNotes(
                vegetarian: (bool)TestData.Booking.Vegetarian,
                notes: TestData.Booking.Notes.ToString()
            );

            // Step 3
            booking.Step3_FillCustomer(
                title: TestData.Booking.Title.ToString(),
                first: TestData.Booking.FirstName.ToString(),
                last: TestData.Booking.LastName.ToString(),
                email: TestData.Booking.Email.ToString(),
                phone: TestData.Booking.Phone.ToString(),
                city: TestData.Booking.City.ToString(),
                postal: TestData.Booking.PostalCode.ToString(),
                country: TestData.Booking.Country.ToString(),
                province: TestData.Booking.Province.ToString()
            );

            // Summary check
            booking.SummaryCheck(
                TestData.Booking.FirstName.ToString(),
                TestData.Booking.LastName.ToString(),
                TestData.Booking.Email.ToString(),
                "Vegetarian",
                TestData.Booking.Notes.ToString()
            );

            booking.SendConfirmation();
        }
    }
}