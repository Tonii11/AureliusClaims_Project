// wwwroot/js/claim-calculator.js
document.addEventListener('DOMContentLoaded', function() {
    const hoursInput = document.getElementById('HoursWorked');
    const rateInput = document.getElementById('HourlyRate');
    const totalDisplay = document.getElementById('totalAmount');
    
    if (hoursInput && rateInput && totalDisplay) {
        function calculateTotal() {
            const hours = parseFloat(hoursInput.value) || 0;
            const rate = parseFloat(rateInput.value) || 0;
            const total = hours * rate;
            
            totalDisplay.textContent = 'R ' + total.toFixed(2);
            
            // Validation feedback
            validateInputs(hours, rate);
        }
        
        function validateInputs(hours, rate) {
            const isValidHours = hours >= 1 && hours <= 200;
            const isValidRate = rate >= 50 && rate <= 1000;
            
            hoursInput.classList.toggle('is-invalid', !isValidHours);
            hoursInput.classList.toggle('is-valid', isValidHours);
            
            rateInput.classList.toggle('is-invalid', !isValidRate);
            rateInput.classList.toggle('is-valid', isValidRate);
        }
        
        hoursInput.addEventListener('input', calculateTotal);
        rateInput.addEventListener('input', calculateTotal);
        
        // Initial calculation
        calculateTotal();
    }
});