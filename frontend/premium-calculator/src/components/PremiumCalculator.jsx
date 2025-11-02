import { useState, useEffect } from 'react';
import {
  Box,
  Card,
  CardContent,
  Typography,
  TextField,
  MenuItem,
  Button,
  Container,
  InputAdornment,
  Alert,
  Snackbar,
  CircularProgress
} from '@mui/material';
import { LocalizationProvider } from '@mui/x-date-pickers';
import { DatePicker } from '@mui/x-date-pickers/DatePicker';
import { AdapterDayjs } from '@mui/x-date-pickers/AdapterDayjs';
import dayjs from 'dayjs';

const PremiumCalculator = () => {
  const [formData, setFormData] = useState({
    name: '',
    ageNextBirthday: '',
    dateOfBirth: '',
    occupation: '',
    deathSumInsured: ''
  });
  const [premium, setPremium] = useState(null);
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const [occupations, setOccupations] = useState([]);
  const [loadingOccupations, setLoadingOccupations] = useState(false);
  const [snackbar, setSnackbar] = useState({
    open: false,
    message: '',
    severity: 'success'
  });

  useEffect(() => {
    const fetchOccupations = async () => {
      setLoadingOccupations(true);
      try {
        const response = await fetch('/api/v1/Premium/occupations', {
          headers: {
            'Accept': 'application/json'
          },
          credentials: 'include'
        });

        if (!response.ok) {
          throw new Error('Failed to fetch occupations');
        }

        const data = await response.json();
        setOccupations(data);
      } catch (error) {
        console.error('Error fetching occupations:', error);
        setSnackbar({
          open: true,
          message: 'Failed to load occupations',
          severity: 'error'
        });
      } finally {
        setLoadingOccupations(false);
      }
    };

    fetchOccupations();
  }, []);

  const validateForm = (data = formData) => {
    const newErrors = {};
    if (!data.name.trim()) {
      newErrors.name = 'Name is required';
    }
    if (!data.ageNextBirthday) {
      newErrors.ageNextBirthday = 'Age Next Birthday is required';
    }
    if (!data.dateOfBirth) {
      newErrors.dateOfBirth = 'Date of Birth is required';
    }
    if (!data.occupation) {
      newErrors.occupation = 'Occupation is required';
    }
    if (!data.deathSumInsured) {
      newErrors.deathSumInsured = 'Death Sum Insured is required';
    }
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  // Extracted performCalculation so it can be called from other places
  const performCalculation = async (dataToSend) => {
    if (loading) return; // avoid duplicate calls
    setLoading(true);
    try {
      const response = await fetch('/api/v1/Premium/calculate', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Accept': 'application/json'
        },
        credentials: 'include',
        body: JSON.stringify(dataToSend),
      });

      if (!response.ok) {
        throw new Error('Failed to calculate premium');
      }

      const data = await response.json();
      // backend returns monthlyPremium (previously used) or premium - handle both
      setPremium(data.monthlyPremium ?? data.premium ?? null);
      setSnackbar({
        open: true,
        message: 'Premium calculated successfully',
        severity: 'success'
      });
    } catch (error) {
      console.error('Error calculating premium:', error);
      setSnackbar({
        open: true,
        message: 'Failed to calculate premium',
        severity: 'error'
      });
      setPremium(null);
    } finally {
      setLoading(false);
    }
  };

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    const newFormData = {
      ...formData,
      [name]: value
    };
    setFormData(newFormData);
    if (errors[name]) {
      setErrors(prev => ({
        ...prev,
        [name]: ''
      }));
    }

    // If occupation changed, trigger calculation automatically when form is valid
    if (name === 'occupation') {
      const isValid = validateForm(newFormData);
      if (isValid) {
        performCalculation(newFormData);
      }
    }
  };

  const calculatePremium = async (e) => {
    e.preventDefault();
    if (!validateForm()) return;
    await performCalculation(formData);
  };

  return (
    <LocalizationProvider dateAdapter={AdapterDayjs}>
      <Container maxWidth="sm" sx={{ height: '100%' }}>
        <Card elevation={3} sx={{
          backdropFilter: 'blur(10px)',
          backgroundColor: 'rgba(255, 255, 255, 0.95)',
        }}>
          <CardContent sx={{ px: 4, py: 5 }}>
            <Typography variant="h4" component="h1" gutterBottom align="center" color="primary">
              Premium Calculator
            </Typography>
            
            <Box component="form" onSubmit={calculatePremium} noValidate sx={{ mt: 3 }}>
              <Box sx={{ display: 'grid', gap: 3 }}>
                <TextField
                  fullWidth
                  label="Name"
                  name="name"
                  value={formData.name}
                  onChange={handleInputChange}
                  error={!!errors.name}
                  helperText={errors.name}
                  variant="outlined"
                />

                <TextField
                  fullWidth
                  label="Age Next Birthday"
                  name="ageNextBirthday"
                  type="number"
                  value={formData.ageNextBirthday}
                  onChange={handleInputChange}
                  error={!!errors.ageNextBirthday}
                  helperText={errors.ageNextBirthday}
                  InputProps={{
                    inputProps: { min: 1 }
                  }}
                  variant="outlined"
                />

                <DatePicker
                  label="Date of Birth"
                  value={formData.dateOfBirth ? dayjs(formData.dateOfBirth) : null}
                  onChange={(date) => handleInputChange({
                    target: {
                      name: 'dateOfBirth',
                      value: date ? date.format('YYYY-MM') : ''
                    }
                  })}
                  views={['year', 'month']}
                  slotProps={{
                    textField: {
                      fullWidth: true,
                      error: !!errors.dateOfBirth,
                      helperText: errors.dateOfBirth
                    }
                  }}
                />

                <TextField
                  select
                  fullWidth
                  label="Occupation"
                  name="occupation"
                  value={formData.occupation}
                  onChange={handleInputChange}
                  error={!!errors.occupation}
                  helperText={errors.occupation || (loadingOccupations ? 'Loading occupations...' : '')}
                  disabled={loadingOccupations}
                  variant="outlined"
                >
                  <MenuItem value="">
                    <em>Select an occupation</em>
                  </MenuItem>
                  {occupations.map((occupation) => (
                    <MenuItem key={occupation.id} value={occupation.name}>
                      {occupation.name}
                    </MenuItem>
                  ))}
                </TextField>

                <TextField
                  fullWidth
                  label="Death - Sum Insured"
                  name="deathSumInsured"
                  type="number"
                  value={formData.deathSumInsured}
                  onChange={handleInputChange}
                  error={!!errors.deathSumInsured}
                  helperText={errors.deathSumInsured}
                  InputProps={{
                    startAdornment: <InputAdornment position="start">$</InputAdornment>,
                    inputProps: { min: 0 }
                  }}
                  variant="outlined"
                />
              </Box>

              <Box sx={{ mt: 4, display: 'flex', justifyContent: 'center' }}>
                <Button
                  type="submit"
                  variant="contained"
                  size="large"
                  disabled={loading}
                  sx={{ minWidth: 200 }}
                >
                  {loading ? (
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                      <CircularProgress size={20} color="inherit" />
                      <span>Calculating...</span>
                    </Box>
                  ) : (
                    'Calculate Premium'
                  )}
                </Button>
              </Box>

              {premium !== null && (
                <Box sx={{ mt: 4, textAlign: 'center' }}>
                  <Card variant="outlined" sx={{ display: 'inline-block', minWidth: 300, p: 2 }}>
                    <Typography variant="h6" color="primary" gutterBottom>
                      Monthly Premium
                    </Typography>
                    <Typography variant="h4" color="success.main">
                      ${premium}
                    </Typography>
                  </Card>
                </Box>
              )}
            </Box>
          </CardContent>
        </Card>

        <Snackbar
          open={snackbar.open}
          autoHideDuration={6000}
          onClose={() => setSnackbar(prev => ({ ...prev, open: false }))}
        >
          <Alert
            onClose={() => setSnackbar(prev => ({ ...prev, open: false }))}
            severity={snackbar.severity}
            sx={{ width: '100%' }}
          >
            {snackbar.message}
          </Alert>
        </Snackbar>
      </Container>
    </LocalizationProvider>
  );
};

export default PremiumCalculator;