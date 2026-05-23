import React, { useState } from 'react';
import axios from 'axios';

const ResumeUploader = () => {
  const [file, setFile] = useState(null);
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const handleFileChange = (e) => {
    setFile(e.target.files[0]);
    setResult(null);
    setError(null);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!file) return;
    const formData = new FormData();
    formData.append('file', file);
    setLoading(true);
    try {
      const response = await axios.post('http://localhost:5146/api/Resume/analyze', formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
      setResult(response.data);
    } catch (err) {
      setError(err.response?.data || err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="uploader-container">
      <form onSubmit={handleSubmit} className="uploader-form">
        <h2>Upload Your Resume</h2>
        <input type="file" accept=".pdf,.doc,.docx" onChange={handleFileChange} className="file-input" />
        <button type="submit" disabled={loading} className="submit-button">
          {loading ? 'Analyzing…' : 'Analyze'}
        </button>
      </form>
      {error && <div className="error-message">Error: {error}</div>}
      {result && (
        <div className="result-card">
          <h3>Analysis Result</h3>
          <pre>{JSON.stringify(result, null, 2)}</pre>
        </div>
      )}
    </div>
  );
};

export default ResumeUploader;
